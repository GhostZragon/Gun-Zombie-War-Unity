# Gun Zombie War

Cập nhật lần cuối 20/12/2026

## Gameplay

Game bắn zombie góc nhìn từ trên xuống. Dùng joystick để di chuyển, nhân vật tự xoay về phía zombie gần nhất trong tầm. Nhấn hoặc giữ Fire để bắn. Dọn hết zombie trong khu để mở cổng sang khu tiếp theo.

Mỗi màn có hai khu. Người chơi có thể đổi giữa Rifle và Shotgun, nạp đạn và mang tối đa 3 quả bom. Bom tự hồi theo thời gian.

## Project Setup

- Unity 6000.0.72f1 (URP) · Android · Màn hình ngang.
- Mở [Gameplay.unity](Assets/_Project/Scenes/Gameplay.unity) và nhấn Play. Bản đồ được nạp tự động.
- Mã nguồn và nội dung chính nằm trong [Assets/_Project](Assets/_Project).

## Technical Notes

- **Cấu trúc** — Code chia theo tính năng trong `Features`. Gameplay và UI trao đổi qua event. Dữ liệu súng, zombie và âm thanh dùng ScriptableObject.
- **Nhân vật** — CharacterController xử lý di chuyển, Cinemachine bám theo người chơi. Blend Tree điều khiển hướng chạy, Avatar Mask tách phần thân trên để vừa chạy vừa bắn.
- **Chiến đấu** — Súng dùng raycast. Bom gây sát thương theo khoảng cách và tạo lực đẩy.
- **Zombie** — NavMeshAgent tìm đường. EnemySpawner tái sử dụng zombie qua object pool. Khi chết, zombie chuyển sang ragdoll rồi tan biến. Flash và dissolve dùng MaterialPropertyBlock.

## Level Configuration

[LevelConfig.asset](Assets/_Project/Features/Level/LevelConfig.asset) quy định thứ tự màn. `LevelManager` nạp từng scene bản đồ bằng `LoadSceneMode.Additive`, giữ scene Gameplay hoạt động.

Chỉnh số zombie, giới hạn cùng lúc, nhịp spawn và thời gian hồi bom trong mục `Combat` trên prefab tương ứng.

| Màn | Prefab | Zombie mỗi khu | Tối đa cùng lúc | Hồi 1 bom |
| --- | --- | ---: | ---: | ---: |
| 1 | [Level_03](Assets/_Project/Features/Level/Level_03.prefab) | 30 | 10 | 15 giây |
| 2 | [Level_04](Assets/_Project/Features/Level/Level_04.prefab) | 35 | 12 | 12 giây |

## Known Issues

- **Weapon aim** — Hướng bắn chiếu trên mặt phẳng ngang, dễ lệch khi đứng khác độ cao với mục tiêu.
- **AI di chuyển** — Zombie có thể bị kẹt ở góc vật cản hoặc lối hẹp.
- **Auto target** — Ưu tiên khoảng cách, có thể chọn zombie sau vật cản.

## Chưa hoàn thiện

- **Hiển thị mục tiêu** — Chưa có dấu hiệu rõ cho biết đang nhắm vào zombie nào hoặc khi nào đổi mục tiêu.
- **Biến thể zombie** — Có dữ liệu zombie nhanh và zombie lớn, chưa đưa vào các đợt spawn.

## Assets & Tools

Một số asset được lấy từ Pixabay và itch.io. Danh sách dưới đây chỉ gồm các pack và công cụ nhận diện được trong project.

- Nhân vật và animation — Survivalist, Shirtless Zombie Free (NewPunch), Human Animations và Zombie Animations (Kevin Iglesias).
- Môi trường — Military Free (ithappy), Prototype Packs (Kenney).
- Súng, âm thanh và hiệu ứng — Low Poly Guns, PostApocalypseGunsDemo, WarFX (JMO Assets), Voronoi Dissolve (CC0 Shaders).
- Package và plugin — Cinemachine, Input System, AI Navigation, TextMesh Pro, DOTween, UniTask, Odin Inspector.
