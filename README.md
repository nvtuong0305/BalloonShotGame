# Balloon Shot

Game Unity 2D màn hình dọc. Chạm vào bóng trên Android hoặc bấm chuột trái trên PC.

- **Arcade** có 3 mạng. Mỗi bóng thoát lấy một mạng. Bóng bay nhanh và xuất hiện dày hơn theo thời gian và điểm.
- **Thử thách 60 giây** có đồng hồ và kỷ lục riêng. Bóng thoát làm đứt combo. Lượt kết thúc khi hết giờ.
- Bóng vàng có hình thoi cho 3 điểm gốc. Bóng xanh có biểu tượng đồng hồ làm chậm bóng trong 3,5 giây. Nổ liên tiếp trong 2,2 giây để giữ combo. Điểm thưởng combo tăng ở bóng thứ 5 và thứ 9.
- Kỷ lục, huy hiệu 30 điểm và combo 10, âm lượng, tắt tiếng và Giảm hiệu ứng được lưu trên thiết bị.

## Mở dự án

Giải nén ZIP vào thư mục riêng. Trong Unity Hub, chọn **Add → Add project from disk** rồi chọn thư mục chứa `Assets`, `Packages` và `ProjectSettings`. Dùng Unity **6000.4.7f1**, mở `Assets/Scenes/Menu.unity` và bấm **Play**. Để build Android, cài Android Build Support cùng SDK, NDK và OpenJDK cho phiên bản Editor này.

## Checklist chơi thử

1. Chọn **Chơi Arcade**, bắn một bóng nhiều lần và bắn sát mép trên. Kiểm tra điểm, combo và mạng chỉ thay đổi một lần cho mỗi bóng.
2. Bấm **Tạm dừng**, thử chạm vào vùng có bóng, rồi bấm **Tiếp tục**. Trên PC, cũng có thể dùng Esc.
3. Để ba bóng thoát. Kiểm tra kết quả, combo cao nhất, **Chơi lại** về 0 điểm và 3 mạng, rồi **Về menu**.
4. Thử bóng vàng, bóng xanh đồng hồ và mốc huy hiệu. Trong **Thử thách 60 giây**, kiểm tra đồng hồ đứng yên khi tạm dừng, kết quả xuất hiện khi hết giờ và kỷ lục được lưu riêng.
5. Đổi âm lượng nhạc và hiệu ứng âm, thử tắt tiếng và Giảm hiệu ứng. Đóng rồi mở lại game để kiểm tra cài đặt, kỷ lục và huy hiệu.
6. Trên Android, thử vùng an toàn ở màn hình có tai thỏ, chạm nhiều ngón, nút UI và âm lượng thực tế.

Đã kiểm tra tĩnh mã C#, liên kết scene và prefab, Build Settings, metadata và bộ ký tự tiếng Việt. Biên dịch Unity, Play Mode và Android thật vẫn cần chạy trên máy có Editor.
