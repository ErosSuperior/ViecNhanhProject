namespace ViecNhanh.Application.Interfaces.Services
{
    /// <summary>
    /// Service để hash và mask các dữ liệu nhạy cảm như CCCD, Mã số thuế, Số ĐKKD
    /// Sử dụng SHA-256 với salt để hash
    /// </summary>
    public interface ISensitiveDataHasher
    {
        /// <summary>
        /// Hash một chuỗi nhạy cảm sử dụng SHA-256 với salt
        /// </summary>
        /// <param name="input">Dữ liệu gốc (CCCD, MST, GPKD...)</param>
        /// <returns>Hash string (64 ký tự hex)</returns>
        string Hash(string input);

        /// <summary>
        /// Kiểm tra xem input có khớp với hash đã lưu không
        /// </summary>
        /// <param name="input">Dữ liệu gốc cần kiểm tra</param>
        /// <param name="storedHash">Hash đã lưu trong database</param>
        /// <returns>True nếu khớp</returns>
        bool Verify(string input, string storedHash);

        /// <summary>
        /// Mask số CCCD (12 số): hiển thị 3 số đầu và 3 số cuối
        /// VD: 012345678901 -> 012***901
        /// </summary>
        /// <param name="cccdNumber">Số CCCD đầy đủ</param>
        /// <returns>Số CCCD đã mask</returns>
        string MaskCccd(string cccdNumber);

        /// <summary>
        /// Mask mã số thuế: hiển thị 4 số cuối
        /// VD: 0312345678 -> ***5678
        /// </summary>
        /// <param name="taxCode">Mã số thuế đầy đủ</param>
        /// <returns>Mã số thuế đã mask</returns>
        string MaskTaxCode(string taxCode);

        /// <summary>
        /// Mask số đăng ký kinh doanh: hiển thị 4 ký tự cuối
        /// VD: 0312345678-001 -> ***-001
        /// </summary>
        /// <param name="businessRegNo">Số ĐKKD đầy đủ</param>
        /// <returns>Số ĐKKD đã mask</returns>
        string MaskBusinessRegNo(string businessRegNo);

        /// <summary>
        /// Mask số điện thoại: hiển thị 3 số đầu và 3 số cuối
        /// VD: 0901234567 -> 090***567
        /// </summary>
        /// <param name="phoneNumber">Số điện thoại đầy đủ</param>
        /// <returns>Số điện thoại đã mask</returns>
        string MaskPhoneNumber(string phoneNumber);

        /// <summary>
        /// Mask email: hiển thị 2 ký tự đầu và domain
        /// VD: example@gmail.com -> ex***@gmail.com
        /// </summary>
        /// <param name="email">Email đầy đủ</param>
        /// <returns>Email đã mask</returns>
        string MaskEmail(string email);
    }
}
