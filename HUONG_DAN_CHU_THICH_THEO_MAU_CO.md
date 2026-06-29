# Hướng dẫn chú thích code theo mẫu cô giao

File code trong bản này đã được bổ sung chú thích theo hướng:

1. Có chú thích đầu file để nói file thuộc phần nào của dự án.
2. Có chú thích trước class/interface/enum để giải thích vai trò của lớp.
3. Có chú thích trước hàm/action/service method để giải thích:
   - Tên hàm
   - Mục đích của hàm
   - Tham số truyền vào
   - Kết quả trả về
4. Có chú thích cho thuộc tính quan trọng trong Model và ViewModel.

Các chú thích sử dụng dạng `// -----` tương tự mẫu trên slide cô chiếu, nhưng viết theo cú pháp phù hợp với C# để không làm lỗi chương trình.

Lưu ý: Thư mục `Migrations` là code tự sinh bởi Entity Framework nên không chỉnh sửa nhiều để tránh rối và hạn chế lỗi khi update database.
