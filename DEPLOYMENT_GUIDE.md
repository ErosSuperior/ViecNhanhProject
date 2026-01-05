# VIỆC NHANH - DEPLOYMENT GUIDE

## 🚀 Quick Start (Development)

### Prerequisites
- .NET 8 SDK
- MySQL 8.0+
- Docker Desktop (optional)

### Option 1: Local Development

1. **Setup Database:**
```bash
mysql -u root -p < exedatabase.sql
mysql -u root -p viecnhanh < seed_improvements.sql
```

2. **Update Connection String:**
Edit `ViecNhanh/ViecNhanh.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=viecnhanh;User=root;Password=yourpassword;"
  }
}
```

3. **Run Application:**
```bash
cd ViecNhanh/ViecNhanh.API
dotnet run
```

4. **Access:**
- Web UI: https://localhost:5001
- Swagger: https://localhost:5001/swagger

### Option 2: Docker Compose (Recommended)

```bash
# Build and run all services
docker-compose up -d

# View logs
docker-compose logs -f api

# Stop
docker-compose down
```

Access at: http://localhost:5000

---

## 🌐 Production Deployment

### Azure Deployment

**1. Create Resources:**
```bash
# Resource Group
az group create --name viecnhanh-rg --location southeastasia

# App Service Plan
az appservice plan create --name viecnhanh-plan --resource-group viecnhanh-rg --sku B2 --is-linux

# Web App
az webapp create --resource-group viecnhanh-rg --plan viecnhanh-plan --name viecnhanh-api --deployment-container-image-name viecnhanh/api:latest

# MySQL Database
az mysql flexible-server create --name viecnhanh-mysql --resource-group viecnhanh-rg --location southeastasia --admin-user viecnhanh --admin-password [SecurePassword] --sku-name Standard_B2s --tier Burstable --public-access 0.0.0.0 --storage-size 32 --version 8.0.21

# Redis Cache
az redis create --location southeastasia --name viecnhanh-redis --resource-group viecnhanh-rg --sku Basic --vm-size c0
```

**2. Configure App Settings:**
```bash
az webapp config appsettings set --resource-group viecnhanh-rg --name viecnhanh-api --settings \
  ConnectionStrings__DefaultConnection="Server=viecnhanh-mysql.mysql.database.azure.com;Database=viecnhanh;User=viecnhanh;Password=[password]" \
  Jwt__Secret="[your-jwt-secret]" \
  Redis__ConnectionString="viecnhanh-redis.redis.cache.windows.net:6380,password=[redis-key],ssl=True"
```

**3. Deploy:**
```bash
# Using GitHub Actions (see .github/workflows/ci-cd.yml)
git push origin main
```

### AWS Deployment

**1. Create ECS Cluster:**
```bash
aws ecs create-cluster --cluster-name viecnhanh-cluster

# Create RDS MySQL
aws rds create-db-instance \
  --db-instance-identifier viecnhanh-db \
  --db-instance-class db.t3.micro \
  --engine mysql \
  --engine-version 8.0 \
  --master-username viecnhanh \
  --master-user-password [password] \
  --allocated-storage 20

# Create ElastiCache Redis
aws elasticache create-cache-cluster \
  --cache-cluster-id viecnhanh-cache \
  --cache-node-type cache.t3.micro \
  --engine redis \
  --num-cache-nodes 1
```

**2. Push Docker Image:**
```bash
# Login to ECR
aws ecr get-login-password --region ap-southeast-1 | docker login --username AWS --password-stdin [account-id].dkr.ecr.ap-southeast-1.amazonaws.com

# Tag and push
docker tag viecnhanh-api:latest [account-id].dkr.ecr.ap-southeast-1.amazonaws.com/viecnhanh-api:latest
docker push [account-id].dkr.ecr.ap-southeast-1.amazonaws.com/viecnhanh-api:latest
```

---

## 📊 Monitoring & Logging

### Application Insights (Azure)
```bash
az monitor app-insights component create \
  --app viecnhanh-insights \
  --location southeastasia \
  --resource-group viecnhanh-rg \
  --application-type web
```

### CloudWatch (AWS)
- Logs automatically sent to CloudWatch Logs
- Create alarms for error rates, latency

---

## 🔐 Security Checklist

- [ ] Change JWT secret in production
- [ ] Enable HTTPS only
- [ ] Configure CORS properly
- [ ] Setup firewall rules (allow only necessary IPs)
- [ ] Enable SSL for MySQL connection
- [ ] Use Azure Key Vault / AWS Secrets Manager for secrets
- [ ] Enable rate limiting
- [ ] Configure Content Security Policy
- [ ] Regular security updates

---

## 📈 Scaling Strategy

### Horizontal Scaling
```bash
# Azure
az webapp scale --resource-group viecnhanh-rg --name viecnhanh-api --instance-count 3

# AWS ECS
aws ecs update-service --cluster viecnhanh-cluster --service viecnhanh-service --desired-count 3
```

### Database Read Replicas
- MySQL: Create read replicas for read-heavy workloads
- Use connection string routing (write to primary, read from replica)

### CDN Setup
- Azure Front Door or CloudFront for static assets
- Improve global performance

---

## 🔄 Database Migrations

### Initial Setup:
```bash
cd ViecNhanh/ViecNhanh.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../ViecNhanh.API
dotnet ef database update --startup-project ../ViecNhanh.API
```

### Add Migration:
```bash
dotnet ef migrations add YourMigrationName --startup-project ../ViecNhanh.API
dotnet ef database update --startup-project ../ViecNhanh.API
```

---

## 📞 Health Checks

Add to Program.cs:
```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>()
    .AddRedis(builder.Configuration["Redis:ConnectionString"]);

app.MapHealthChecks("/health");
```

Access: `GET /health` → Returns 200 if healthy

---

## 🧪 Testing

### Run Tests:
```bash
# Unit tests
dotnet test ViecNhanh/ViecNhanh.Tests/

# With coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
```

### Load Testing:
```bash
# Using Apache Bench
ab -n 1000 -c 100 https://localhost:5001/api/jobs

# Using k6
k6 run loadtest.js
```

---

## 🔧 Troubleshooting

### Database Connection Issues
- Check MySQL is running: `mysql -u root -p -e "SELECT 1"`
- Verify connection string
- Check firewall rules

### JWT Token Issues
- Verify secret length (min 256 bits)
- Check token expiry
- Validate issuer/audience

### Spatial Query Issues  
- Ensure MySQL 8.0.16+ (for CHECK constraints)
- Verify spatial indexes created
- Check SRID 4326 for coordinates

---

## 📝 Environment Variables

### Required:
- `ConnectionStrings__DefaultConnection`
- `Jwt__Secret`
- `Jwt__Issuer`
- `Jwt__Audience`

### Optional:
- `Redis__ConnectionString`
- `SendGrid__ApiKey`
- `Twilio__AccountSid`
- `Firebase__ProjectId`
- `VNPay__TmnCode`
- `Momo__PartnerCode`

---

**Ready for production! 🎉**

