using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using ViecNhanh.Application.Interfaces.Services;

namespace ViecNhanh.Infrastructure.Services
{
    /// <summary>
    /// Service để hash và mask các dữ liệu nhạy cảm như CCCD, Mã số thuế, Số ĐKKD
    /// Sử dụng SHA-256 với salt để hash
    /// 
    /// QUAN TRỌNG: Salt nên được lưu trong appsettings.json hoặc Azure Key Vault
    /// và KHÔNG được commit vào source control
    /// </summary>
    public class SensitiveDataHasher : ISensitiveDataHasher
    {
        private readonly string _salt;

        public SensitiveDataHasher(IConfiguration configuration)
        {
            // Lấy salt từ configuration
            // Nếu không có, sử dụng default salt (CHỈ CHO DEVELOPMENT)
            _salt = configuration["Security:HashSalt"] 
                ?? "VIECNHANH_DEFAULT_SALT_CHANGE_IN_PRODUCTION";
        }

        /// <inheritdoc/>
        public string Hash(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Kết hợp input với salt trước khi hash
            var dataToHash = input + _salt;

            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(dataToHash);
            var hash = sha256.ComputeHash(bytes);

            // Chuyển về hex string (64 ký tự)
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        /// <inheritdoc/>
        public bool Verify(string input, string storedHash)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(storedHash))
                return false;

            var computedHash = Hash(input);
            return string.Equals(computedHash, storedHash, StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc/>
        public string MaskCccd(string cccdNumber)
        {
            if (string.IsNullOrEmpty(cccdNumber))
                return string.Empty;

            // CCCD có 12 số, hiển thị 3 đầu + 3 cuối
            // VD: 012345678901 -> 012***901
            if (cccdNumber.Length < 6)
                return cccdNumber;

            var first = cccdNumber.Substring(0, 3);
            var last = cccdNumber.Substring(cccdNumber.Length - 3);
            return $"{first}***{last}";
        }

        /// <inheritdoc/>
        public string MaskTaxCode(string taxCode)
        {
            if (string.IsNullOrEmpty(taxCode))
                return string.Empty;

            // MST thường có 10-14 số, hiển thị 4 số cuối
            // VD: 0312345678 -> ***5678
            if (taxCode.Length < 4)
                return taxCode;

            var last = taxCode.Substring(taxCode.Length - 4);
            return $"***{last}";
        }

        /// <inheritdoc/>
        public string MaskBusinessRegNo(string businessRegNo)
        {
            if (string.IsNullOrEmpty(businessRegNo))
                return string.Empty;

            // Số ĐKKD có thể có format: 0312345678-001
            // Hiển thị 4 ký tự cuối
            // VD: 0312345678-001 -> ***-001
            if (businessRegNo.Length < 4)
                return businessRegNo;

            var last = businessRegNo.Substring(businessRegNo.Length - 4);
            return $"***{last}";
        }

        /// <inheritdoc/>
        public string MaskPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
                return string.Empty;

            // Số điện thoại VN thường 10-11 số
            // Hiển thị 3 đầu + 3 cuối
            // VD: 0901234567 -> 090***567
            if (phoneNumber.Length < 6)
                return phoneNumber;

            var first = phoneNumber.Substring(0, 3);
            var last = phoneNumber.Substring(phoneNumber.Length - 3);
            return $"{first}***{last}";
        }

        /// <inheritdoc/>
        public string MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return string.Empty;

            var atIndex = email.IndexOf('@');
            if (atIndex <= 0)
                return email;

            // Hiển thị 2 ký tự đầu + domain
            // VD: example@gmail.com -> ex***@gmail.com
            var localPart = email.Substring(0, atIndex);
            var domain = email.Substring(atIndex);

            if (localPart.Length <= 2)
                return $"{localPart}***{domain}";

            var first = localPart.Substring(0, 2);
            return $"{first}***{domain}";
        }
    }
}
