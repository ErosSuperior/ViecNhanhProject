# VIỆC NHANH - API SPECIFICATION

**Version:** 1.0  
**Base URL:** `https://api.viecnhanh.vn` (Production)  
**Base URL:** `https://localhost:5001` (Development)  
**Protocol:** HTTPS  
**Format:** JSON  
**Authentication:** JWT Bearer Token

---

## Table of Contents

1. [Authentication](#authentication)
2. [Users](#users)
3. [Jobs](#jobs)
4. [Applications](#applications)
5. [Reviews](#reviews)
6. [Verification](#verification)
7. [Subscriptions](#subscriptions)
8. [Notifications](#notifications)
9. [Reports](#reports)
10. [Staff Operations](#staff-operations)
11. [Admin Operations](#admin-operations)
12. [Common Responses](#common-responses)
13. [Error Codes](#error-codes)
14. [Rate Limiting](#rate-limiting)

---

## Authentication

### POST /api/auth/register
**Description:** Register a new user account  
**Authentication:** None  
**Rate Limit:** 5 requests/hour per IP

**Request Body:**
```json
{
  "email": "user@example.com",
  "phone": "+84912345678",
  "password": "SecurePass123!",
  "displayName": "Nguyễn Văn A",
  "role": "JOB_SEEKER"
}
```

**Response:** `201 Created`
```json
{
  "userId": 123,
  "email": "user@example.com",
  "role": "JOB_SEEKER",
  "handle": "nguyenvana123",
  "message": "Registration successful. Please check your email to verify."
}
```

**Errors:**
- `400 Bad Request` - Validation failed
- `409 Conflict` - Email/phone already exists

---

### POST /api/auth/login
**Description:** Login and receive JWT tokens  
**Authentication:** None  
**Rate Limit:** 5 requests/15 minutes per IP

**Request Body:**
```json
{
  "emailOrPhone": "user@example.com",
  "password": "SecurePass123!"
}
```

**Response:** `200 OK`
```json
{
  "accessToken": "eyJhbGc...",
  "refreshToken": "def502...",
  "expiresIn": 3600,
  "user": {
    "id": 123,
    "email": "user@example.com",
    "displayName": "Nguyễn Văn A",
    "role": "JOB_SEEKER",
    "verified": false
  }
}
```

**Errors:**
- `401 Unauthorized` - Invalid credentials
- `403 Forbidden` - Account suspended
- `429 Too Many Requests` - Too many failed attempts

---

### POST /api/auth/refresh
**Description:** Refresh access token  
**Authentication:** None  
**Rate Limit:** 20 requests/hour

**Request Body:**
```json
{
  "refreshToken": "def502..."
}
```

**Response:** `200 OK`
```json
{
  "accessToken": "eyJhbGc...",
  "refreshToken": "abc123...",
  "expiresIn": 3600
}
```

---

### POST /api/auth/verify-email
**Description:** Verify email with OTP  
**Authentication:** None  
**Rate Limit:** 10 requests/hour

**Request Body:**
```json
{
  "email": "user@example.com",
  "otpCode": "123456"
}
```

**Response:** `200 OK`
```json
{
  "message": "Email verified successfully",
  "emailVerified": true
}
```

---

### POST /api/auth/logout
**Description:** Logout and revoke refresh token  
**Authentication:** Required  
**Rate Limit:** 100 requests/hour

**Request Body:**
```json
{
  "refreshToken": "def502..."
}
```

**Response:** `200 OK`

---

## Users

### GET /api/users/me
**Description:** Get current user profile  
**Authentication:** Required  
**Rate Limit:** 100 requests/hour

**Response:** `200 OK`
```json
{
  "id": 123,
  "email": "user@example.com",
  "phone": "+84912345678",
  "displayName": "Nguyễn Văn A",
  "avatarUrl": "https://cdn.../avatar.jpg",
  "role": "JOB_SEEKER",
  "emailVerified": true,
  "phoneVerified": false,
  "verifiedBadge": false,
  "trustScore": {
    "score": 65.5,
    "level": "GOOD",
    "totalReviews": 10,
    "averageRating": 4.5
  },
  "createdAt": "2026-01-01T00:00:00Z"
}
```

---

### PUT /api/users/me
**Description:** Update current user profile  
**Authentication:** Required  
**Rate Limit:** 20 requests/hour

**Request Body:**
```json
{
  "displayName": "Nguyễn Văn A Updated",
  "phone": "+84987654321"
}
```

**Response:** `200 OK`

---

### PUT /api/users/me/avatar
**Description:** Upload user avatar  
**Authentication:** Required  
**Rate Limit:** 10 requests/hour  
**Content-Type:** `multipart/form-data`

**Request Body:**
```
avatar: [file] (max 5MB, jpg/png/webp)
```

**Response:** `200 OK`
```json
{
  "avatarUrl": "https://cdn.../avatar.jpg"
}
```

---

## Jobs

### GET /api/jobs
**Description:** Search jobs with filters  
**Authentication:** Optional (better results when authenticated)  
**Rate Limit:** 100 requests/hour

**Query Parameters:**
- `keyword` (string): Search in title/description
- `categoryId` (int): Filter by category
- `lat` (float): Latitude for location search
- `lng` (float): Longitude for location search
- `radius` (int): Radius in km (default: 10, max: 50)
- `salaryMin` (decimal): Minimum salary
- `salaryMax` (decimal): Maximum salary
- `jobType` (string): HOURLY or SHIFT
- `isFlashJob` (bool): Flash jobs only
- `verifiedOnly` (bool): Verified employers only
- `page` (int): Page number (default: 1)
- `pageSize` (int): Items per page (default: 20, max: 50)

**Response:** `200 OK`
```json
{
  "items": [
    {
      "id": 456,
      "title": "Nhân viên phục vụ part-time",
      "description": "Làm việc tại quán café...",
      "categoryId": 1,
      "categoryName": "F&B",
      "jobType": "SHIFT",
      "salaryMin": 25000,
      "salaryMax": 30000,
      "salaryUnit": "VND",
      "shiftStart": "2026-01-10T08:00:00Z",
      "shiftEnd": "2026-01-10T17:00:00Z",
      "positionsAvailable": 3,
      "positionsFilled": 1,
      "isFlashJob": false,
      "location": {
        "lat": 10.7769,
        "lng": 106.7009,
        "address": "123 Nguyễn Huệ, Q1, TP.HCM"
      },
      "distance": 2.5,
      "employer": {
        "id": 789,
        "businessName": "Café ABC",
        "verified": true,
        "rating": 4.5,
        "totalReviews": 25
      },
      "requiredSkills": ["Customer Service", "Communication"],
      "mediaUrls": ["https://cdn.../job1.jpg"],
      "createdAt": "2026-01-05T10:00:00Z",
      "expiresAt": "2026-02-05T10:00:00Z"
    }
  ],
  "totalCount": 150,
  "page": 1,
  "pageSize": 20,
  "totalPages": 8
}
```

---

### GET /api/jobs/nearby
**Description:** Get jobs near current location  
**Authentication:** Required  
**Rate Limit:** 50 requests/hour

**Query Parameters:**
- `lat` (float): Required
- `lng` (float): Required
- `radius` (int): Default 5km

**Response:** Similar to GET /api/jobs

---

### GET /api/jobs/{id}
**Description:** Get job details  
**Authentication:** Optional  
**Rate Limit:** 100 requests/hour

**Response:** `200 OK`
```json
{
  "id": 456,
  "title": "Nhân viên phục vụ part-time",
  "description": "Mô tả chi tiết công việc...",
  "categoryId": 1,
  "jobType": "SHIFT",
  "salaryMin": 25000,
  "salaryMax": 30000,
  "positionsAvailable": 3,
  "positionsFilled": 1,
  "isFlashJob": false,
  "flashDeadlineAt": null,
  "status": "OPEN",
  "location": {...},
  "employer": {
    "id": 789,
    "businessName": "Café ABC",
    "businessType": "F&B",
    "verified": true,
    "rating": 4.5,
    "totalReviews": 25,
    "completedJobs": 50,
    "trustLevel": "EXCELLENT"
  },
  "requiredSkills": [...],
  "mediaUrls": [...],
  "applicationsCount": 5,
  "alreadyApplied": false,
  "createdAt": "2026-01-05T10:00:00Z"
}
```

---

### POST /api/jobs
**Description:** Post a new job  
**Authentication:** Required (EMPLOYER role)  
**Rate Limit:** Check subscription limit

**Request Body:**
```json
{
  "title": "Nhân viên phục vụ part-time",
  "description": "Mô tả công việc...",
  "categoryId": 1,
  "jobType": "SHIFT",
  "salaryMin": 25000,
  "salaryMax": 30000,
  "shiftStart": "2026-01-10T08:00:00Z",
  "shiftEnd": "2026-01-10T17:00:00Z",
  "positionsAvailable": 3,
  "location": {
    "lat": 10.7769,
    "lng": 106.7009,
    "address": "123 Nguyễn Huệ, Q1, TP.HCM"
  },
  "requiredSkillIds": [1, 3, 5]
}
```

**Response:** `201 Created`
```json
{
  "jobId": 456,
  "message": "Job posted successfully"
}
```

**Errors:**
- `403 Forbidden` - Subscription limit reached

---

### POST /api/jobs/flash
**Description:** Post a flash job (urgent)  
**Authentication:** Required (EMPLOYER role)  
**Rate Limit:** Check subscription limit

**Request Body:**
```json
{
  "title": "Cần gấp nhân viên phục vụ",
  "description": "...",
  "categoryId": 1,
  "salaryMin": 30000,
  "salaryMax": 40000,
  "flashDeadlineAt": "2026-01-06T18:00:00Z",
  "positionsAvailable": 2,
  "location": {...},
  "requiredSkillIds": [...]
}
```

**Response:** `201 Created`

---

### PUT /api/jobs/{id}
**Description:** Update job  
**Authentication:** Required (Owner or ADMIN)  
**Rate Limit:** 50 requests/hour

**Request Body:** Same as POST /api/jobs

**Response:** `200 OK`

---

### DELETE /api/jobs/{id}
**Description:** Delete job (soft delete)  
**Authentication:** Required (Owner or ADMIN)  
**Rate Limit:** 50 requests/hour

**Response:** `204 No Content`

---

### PUT /api/jobs/{id}/close
**Description:** Close job manually  
**Authentication:** Required (Owner)  
**Rate Limit:** 50 requests/hour

**Response:** `200 OK`

---

## Applications

### POST /api/applications
**Description:** Quick apply to a job  
**Authentication:** Required (JOB_SEEKER role)  
**Rate Limit:** 20 requests/hour

**Request Body:**
```json
{
  "jobId": 456,
  "seekerNote": "Tôi có kinh nghiệm 2 năm..."
}
```

**Response:** `201 Created`
```json
{
  "applicationId": 789,
  "jobId": 456,
  "status": "PENDING",
  "appliedAt": "2026-01-05T15:30:00Z",
  "message": "Application submitted successfully"
}
```

**Errors:**
- `400 Bad Request` - Already applied
- `403 Forbidden` - Job closed or not verified

---

### GET /api/applications/me
**Description:** Get my applications  
**Authentication:** Required (JOB_SEEKER role)  
**Rate Limit:** 100 requests/hour

**Query Parameters:**
- `status` (string): Filter by status
- `page`, `pageSize`

**Response:** `200 OK`
```json
{
  "items": [
    {
      "id": 789,
      "jobId": 456,
      "jobTitle": "Nhân viên phục vụ part-time",
      "employer": {
        "businessName": "Café ABC",
        "rating": 4.5
      },
      "status": "ACCEPTED",
      "appliedAt": "2026-01-05T15:30:00Z",
      "acceptedAt": "2026-01-06T09:00:00Z",
      "employerNote": "Bạn hãy liên hệ với tôi qua số..."
    }
  ],
  "totalCount": 15
}
```

---

### GET /api/jobs/{jobId}/applications
**Description:** Get applications for a job  
**Authentication:** Required (Job owner or ADMIN)  
**Rate Limit:** 100 requests/hour

**Response:** `200 OK`
```json
{
  "items": [
    {
      "id": 789,
      "seeker": {
        "id": 123,
        "displayName": "Nguyễn Văn A",
        "avatarUrl": "...",
        "verified": true,
        "rating": 4.5,
        "completedJobs": 10,
        "trustLevel": "GOOD"
      },
      "status": "PENDING",
      "seekerNote": "...",
      "appliedAt": "2026-01-05T15:30:00Z",
      "skillMatch": 80
    }
  ]
}
```

---

### PUT /api/applications/{id}/accept
**Description:** Accept an application  
**Authentication:** Required (Job owner)  
**Rate Limit:** 50 requests/hour

**Request Body:**
```json
{
  "employerNote": "Bạn đã được chấp nhận. Liên hệ: 0912345678"
}
```

**Response:** `200 OK`
```json
{
  "message": "Application accepted",
  "jobClosed": false
}
```

**Note:** If `positionsFilled >= positionsAvailable`, job is auto-closed.

---

### PUT /api/applications/{id}/reject
**Description:** Reject an application  
**Authentication:** Required (Job owner)  
**Rate Limit:** 50 requests/hour

**Request Body:**
```json
{
  "reason": "Đã tuyển đủ người"
}
```

**Response:** `200 OK`

---

### PUT /api/applications/{id}/cancel
**Description:** Cancel own application  
**Authentication:** Required (Application owner)  
**Rate Limit:** 20 requests/hour

**Response:** `200 OK`

---

### PUT /api/applications/{id}/complete
**Description:** Mark application as completed  
**Authentication:** Required (Job owner)  
**Rate Limit:** 50 requests/hour

**Response:** `200 OK`

---

## Reviews

### POST /api/reviews
**Description:** Create a review  
**Authentication:** Required  
**Rate Limit:** 10 requests/hour

**Request Body:**
```json
{
  "jobId": 456,
  "toUserId": 789,
  "rating": 5,
  "comment": "Employer rất tốt, trả lương đúng hạn"
}
```

**Response:** `201 Created`

**Errors:**
- `400 Bad Request` - Application not completed or already reviewed
- `403 Forbidden` - Cannot review self

---

### GET /api/reviews/user/{userId}
**Description:** Get reviews for a user  
**Authentication:** Optional  
**Rate Limit:** 100 requests/hour

**Response:** `200 OK`
```json
{
  "userId": 789,
  "averageRating": 4.5,
  "totalReviews": 25,
  "reviews": [
    {
      "id": 123,
      "fromUser": {
        "displayName": "Nguyễn Văn A",
        "avatarUrl": "..."
      },
      "jobTitle": "Nhân viên phục vụ",
      "rating": 5,
      "comment": "Rất tốt",
      "createdAt": "2026-01-05T10:00:00Z"
    }
  ]
}
```

---

## Verification

### POST /api/verification/cccd
**Description:** Submit CCCD for verification  
**Authentication:** Required (JOB_SEEKER role)  
**Rate Limit:** 3 requests/day  
**Content-Type:** `multipart/form-data`

**Request Body:**
```
cccdFront: [file]
cccdBack: [file]
portrait: [file]
selfie: [file]
```

**Response:** `201 Created`
```json
{
  "identityId": 456,
  "status": "PENDING",
  "message": "CCCD submitted for verification"
}
```

---

### GET /api/verification/cccd/status
**Description:** Check CCCD verification status  
**Authentication:** Required  
**Rate Limit:** 50 requests/hour

**Response:** `200 OK`
```json
{
  "status": "APPROVED",
  "verifiedAt": "2026-01-06T10:00:00Z",
  "verifiedBadge": true
}
```

---

### POST /api/verification/business
**Description:** Submit business documents  
**Authentication:** Required (EMPLOYER role)  
**Rate Limit:** 3 requests/day  
**Content-Type:** `multipart/form-data`

**Request Body:**
```
legalType: HOUSEHOLD_BUSINESS
businessLicense: [file]
taxCertificate: [file]
storefrontPhoto: [file]
ownerSelfie: [file]
representativeName: "Nguyễn Văn B"
representativePosition: "Chủ hộ"
representativePhone: "+84912345678"
representativeCCCD: "001234567890"
```

**Response:** `201 Created`

---

## Subscriptions

### GET /api/plans
**Description:** Get available subscription plans  
**Authentication:** Optional  
**Rate Limit:** 100 requests/hour

**Response:** `200 OK`
```json
{
  "plans": [
    {
      "id": 1,
      "code": "FREE",
      "name": "Free Plan",
      "description": "Basic features",
      "priceVnd": 0,
      "billingPeriod": "MONTH",
      "features": [
        {"key": "POST_JOBS_PER_MONTH", "value": 3},
        {"key": "MAX_ACTIVE_JOBS", "value": 1},
        {"key": "FLASH_JOBS_PER_MONTH", "value": 0}
      ]
    },
    {
      "id": 2,
      "code": "PRO",
      "name": "Pro Plan",
      "priceVnd": 499000,
      "billingPeriod": "MONTH",
      "features": [
        {"key": "POST_JOBS_PER_MONTH", "value": 50},
        {"key": "FLASH_JOBS_PER_MONTH", "value": 10},
        {"key": "PRIORITY_LISTING", "value": true}
      ]
    }
  ]
}
```

---

### POST /api/subscriptions
**Description:** Subscribe to a plan  
**Authentication:** Required (EMPLOYER role)  
**Rate Limit:** 10 requests/hour

**Request Body:**
```json
{
  "planId": 2,
  "couponCode": "NEWYEAR2026"
}
```

**Response:** `201 Created`
```json
{
  "orderId": 789,
  "orderCode": "VN20260105123456",
  "amount": 499000,
  "discount": 99800,
  "finalAmount": 399200,
  "paymentUrl": "https://vnpay.vn/payment/..."
}
```

---

### GET /api/subscriptions/me
**Description:** Get my active subscription  
**Authentication:** Required  
**Rate Limit:** 100 requests/hour

**Response:** `200 OK`
```json
{
  "planName": "Pro Plan",
  "status": "ACTIVE",
  "startAt": "2026-01-05T00:00:00Z",
  "endAt": "2026-02-05T00:00:00Z",
  "autoRenew": true,
  "usage": {
    "postJobs": {
      "used": 15,
      "limit": 50
    },
    "flashJobs": {
      "used": 3,
      "limit": 10
    }
  }
}
```

---

## Notifications

### GET /api/notifications
**Description:** Get user notifications  
**Authentication:** Required  
**Rate Limit:** 100 requests/hour

**Query Parameters:**
- `isRead` (bool): Filter by read status
- `page`, `pageSize`

**Response:** `200 OK`
```json
{
  "items": [
    {
      "id": 123,
      "type": "APPLICATION_UPDATE",
      "title": "Đơn ứng tuyển được chấp nhận",
      "body": "Bạn đã được chấp nhận cho vị trí...",
      "isRead": false,
      "createdAt": "2026-01-05T10:00:00Z",
      "payload": {
        "applicationId": 789,
        "jobId": 456
      }
    }
  ],
  "unreadCount": 5
}
```

---

### PUT /api/notifications/{id}/read
**Description:** Mark notification as read  
**Authentication:** Required  
**Rate Limit:** 100 requests/hour

**Response:** `200 OK`

---

## Reports

### POST /api/reports
**Description:** Report user/job/review  
**Authentication:** Required  
**Rate Limit:** 10 requests/hour

**Request Body:**
```json
{
  "targetType": "JOB",
  "targetId": 456,
  "category": "SCAM",
  "description": "Công việc này lừa đảo...",
  "evidenceUrls": ["https://..."]
}
```

**Response:** `201 Created`

---

## Staff Operations

### GET /api/staff/verifications/identity
**Description:** Get pending CCCD verifications  
**Authentication:** Required (STAFF or ADMIN role)  
**Rate Limit:** 100 requests/hour

**Response:** `200 OK`
```json
{
  "items": [
    {
      "id": 456,
      "userId": 123,
      "userName": "Nguyễn Văn A",
      "fullName": "NGUYEN VAN A",
      "dateOfBirth": "1990-01-01",
      "cccdMasked": "***567890",
      "documentUrls": {
        "front": "https://...",
        "back": "https://...",
        "portrait": "https://...",
        "selfie": "https://..."
      },
      "status": "PENDING",
      "submittedAt": "2026-01-05T10:00:00Z"
    }
  ]
}
```

---

### POST /api/staff/verifications/identity/{id}/approve
**Description:** Approve CCCD verification  
**Authentication:** Required (STAFF or ADMIN role)  
**Rate Limit:** 50 requests/hour

**Response:** `200 OK`

---

### POST /api/staff/verifications/identity/{id}/reject
**Description:** Reject CCCD verification  
**Authentication:** Required (STAFF or ADMIN role)  
**Rate Limit:** 50 requests/hour

**Request Body:**
```json
{
  "reason": "Thông tin không khớp với CCCD"
}
```

**Response:** `200 OK`

---

### GET /api/staff/reports
**Description:** Get reports queue  
**Authentication:** Required (STAFF or ADMIN role)  
**Rate Limit:** 100 requests/hour

**Response:** Similar structure to pending verifications

---

## Admin Operations

### GET /api/admin/dashboard
**Description:** Get system dashboard stats  
**Authentication:** Required (ADMIN role)  
**Rate Limit:** 50 requests/hour

**Response:** `200 OK`
```json
{
  "users": {
    "total": 50000,
    "newThisMonth": 1500,
    "jobSeekers": 35000,
    "employers": 15000
  },
  "jobs": {
    "active": 5000,
    "totalApplications": 25000,
    "completionRate": 0.85
  },
  "revenue": {
    "thisMonth": 50000000,
    "growth": 0.15
  }
}
```

---

### GET /api/admin/users
**Description:** List all users  
**Authentication:** Required (ADMIN role)  
**Rate Limit:** 100 requests/hour

---

### PUT /api/admin/users/{id}/suspend
**Description:** Suspend a user  
**Authentication:** Required (ADMIN role)  
**Rate Limit:** 20 requests/hour

**Request Body:**
```json
{
  "reason": "Vi phạm điều khoản sử dụng"
}
```

**Response:** `200 OK`

---

## Common Responses

### Success Response Format
```json
{
  "success": true,
  "data": {...},
  "message": "Operation successful"
}
```

### Error Response Format
```json
{
  "success": false,
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Invalid input data",
    "details": [
      {
        "field": "email",
        "message": "Invalid email format"
      }
    ]
  },
  "timestamp": "2026-01-05T10:00:00Z",
  "path": "/api/auth/register"
}
```

---

## Error Codes

| Code | HTTP Status | Description |
|------|-------------|-------------|
| `VALIDATION_ERROR` | 400 | Invalid input data |
| `UNAUTHORIZED` | 401 | Authentication required or token invalid |
| `FORBIDDEN` | 403 | Insufficient permissions |
| `NOT_FOUND` | 404 | Resource not found |
| `CONFLICT` | 409 | Resource already exists |
| `LIMIT_EXCEEDED` | 403 | Subscription limit reached |
| `RATE_LIMIT_EXCEEDED` | 429 | Too many requests |
| `INTERNAL_ERROR` | 500 | Server error |

---

## Rate Limiting

**Headers:**
- `X-RateLimit-Limit`: Total requests allowed
- `X-RateLimit-Remaining`: Remaining requests
- `X-RateLimit-Reset`: Timestamp when limit resets

**Example:**
```
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 95
X-RateLimit-Reset: 1704450000
```

**When Exceeded:**
```
HTTP/1.1 429 Too Many Requests
Retry-After: 3600

{
  "error": {
    "code": "RATE_LIMIT_EXCEEDED",
    "message": "Too many requests. Please try again in 1 hour."
  }
}
```

---

## Authentication

### JWT Token Format
```
Authorization: Bearer eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Token Payload
```json
{
  "sub": "123",
  "email": "user@example.com",
  "role": "JOB_SEEKER",
  "verified": true,
  "iat": 1704441600,
  "exp": 1704445200
}
```

### Refresh Token Rotation
- Each refresh generates new access + refresh tokens
- Old refresh token is revoked
- Prevents token theft

---

## Versioning

**Current Version:** v1  
**URL Pattern:** `/api/v1/...` (optional, defaults to v1)

**Future Versions:**
- Breaking changes → new version (v2)
- Non-breaking changes → same version

---

## Webhooks (Future)

Planned webhooks for:
- Application status changed
- Payment completed
- Verification approved/rejected

---

## Pagination

**Standard Query Parameters:**
- `page` (int): Page number (1-based)
- `pageSize` (int): Items per page (default: 20, max: 100)

**Response Meta:**
```json
{
  "items": [...],
  "pagination": {
    "page": 1,
    "pageSize": 20,
    "totalItems": 500,
    "totalPages": 25,
    "hasNext": true,
    "hasPrevious": false
  }
}
```

---

## Sorting

**Query Parameter:** `sortBy`

**Examples:**
- `sortBy=createdAt:desc`
- `sortBy=salary:asc`
- `sortBy=distance:asc`

---

## Filtering

**Supports:**
- Equality: `status=OPEN`
- Range: `salary>=25000&salary<=50000`
- In: `categoryId=1,2,3`
- Date range: `createdAfter=2026-01-01&createdBefore=2026-01-31`

---

**Total Endpoints:** 60+  
**Documentation Format:** OpenAPI 3.0 (generated by Swashbuckle)  
**Interactive Docs:** `/swagger` endpoint

**Last Updated:** January 5, 2026  
**Version:** 1.0

