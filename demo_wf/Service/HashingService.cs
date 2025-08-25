//using System;
//using System.Security.Cryptography;

//namespace demo_wf.Service
//{
//    public class HashingService
//    {
//        // Kích thước salt (muối) và hash
//        private const int SaltSize = 16; // 128 bit
//        private const int HashSize = 20; // 160 bit
//        private const int Iterations = 10000; // Số lần lặp

//        // Mã hóa mật khẩu
//        public static string HashPassword(string password)
//        {
//            // Tạo salt ngẫu nhiên
//            byte[] salt;
//            new RNGCryptoServiceProvider().GetBytes(salt = new byte[SaltSize]);

//            // Tạo hash
//            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
//            var hash = pbkdf2.GetBytes(HashSize);

//            // Kết hợp salt và hash
//            var hashBytes = new byte[SaltSize + HashSize];
//            Array.Copy(salt, 0, hashBytes, 0, SaltSize);
//            Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

//            // Chuyển đổi sang base64
//            var base64Hash = Convert.ToBase64String(hashBytes);

//            return base64Hash;
//        }

//        // Xác minh mật khẩu
//        public static bool VerifyPassword(string password, string hashedPassword)
//        {
//            // Chuyển đổi từ base64
//            var hashBytes = Convert.FromBase64String(hashedPassword);

//            // Lấy salt
//            var salt = new byte[SaltSize];
//            Array.Copy(hashBytes, 0, salt, 0, SaltSize);

//            // Tạo hash với salt đã lấy
//            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
//            byte[] hash = pbkdf2.GetBytes(HashSize);

//            // So sánh hash
//            for (var i = 0; i < HashSize; i++)
//            {
//                if (hashBytes[i + SaltSize] != hash[i])
//                {
//                    return false;
//                }
//            }
//            return true;
//        }
//    }
//}
