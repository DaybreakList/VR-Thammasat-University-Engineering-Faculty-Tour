# VR Thammasat Engineering Faculty Tour

โครงการทัวร์เสมือนจริงคณะวิศวกรรมศาสตร์ มหาวิทยาลัยธรรมศาสตร์
รายวิชา CN360: Digital and Microcontroller System Development

## ทดลองทัวร์ 360° สี่ชั้น

สำรวจชั้น 1, 3, 4 และ 7 จากภาพจริง 55 จุด เดินไปกลับได้ 56 คู่เส้นทาง เริ่มที่ Northwest Hall ชั้น 1

| อุปกรณ์ | ไฟล์สำหรับทดลอง | เริ่มใช้งาน |
|---|---|---|
| PICO 4 | [ดาวน์โหลด APK สี่ชั้น (303 MB)](https://github.com/DaybreakList/VR-Thammasat-University-Engineering-Faculty-Tour/releases/download/pico4-four-floors-42176ba/VR_TSE_Four_Floor_Tour_PICO4_42176ba.apk) | [ติดตั้งผ่าน USB และ ADB](Docs/INSTALL_AND_PLAY.md#pico-4) แล้วเปิด VR TSE Virtual Tour |
| Windows x64 | [ZIP สี่ชั้น](https://github.com/DaybreakList/VR-Thammasat-University-Engineering-Faculty-Tour/releases/download/windows-x64-four-floors-bf487fc/VR_TSE_Four_Floor_Tour_Windows_x64_bf487fc.zip) | แตกไฟล์ทั้งหมด แล้วเปิด `VR_TSE_Virtual_Tour.exe` |

ดูรายละเอียดและไฟล์ตรวจสอบ SHA-256 ได้ที่ [PICO 4 Release รุ่นทดสอบ](https://github.com/DaybreakList/VR-Thammasat-University-Engineering-Faculty-Tour/releases/tag/pico4-four-floors-42176ba) ไฟล์ `VR_TSE_Virtual_Tour_Pico4.apk` ที่อยู่ระดับบนสุดของคลังเป็นต้นแบบรุ่นเก่า

เล็งวงแหวนเพื่อดูชื่อปลายทาง กด Trigger เพื่อวาร์ป ใช้ **Map** มุมซ้ายบนเพื่อดูหมุดสีส้ม และชี้เลขชั้นมุมขวาบนเพื่อเปิดรายการชั้น

- [วิธีติดตั้ง ใช้คอนโทรลเลอร์ ทดลองบน Windows และแก้ปัญหา](Docs/INSTALL_AND_PLAY.md)
- [System Architecture และตัวอย่างการวาร์ปจากห้อง 302 ไป 301](Docs/SYSTEM_ARCHITECTURE.md)
- [สไลด์ Final Presentation](VR%20Thammasat%20Engineering%20Tour%20-%20Final.pdf)

## เปิดทัวร์ใน Unity

เปิด `My project` ใน Unity **6000.5.9f1** แล้วเปิด `Assets/Scenes/Floor1.unity` และกด Play เพื่อเริ่มที่ Northwest Hall ทัวร์มี 55 จุดในชั้น 1, 3, 4 และ 7 ใช้วงแหวนเพื่อเดิน ปุ่ม **Map** เพื่อดูตำแหน่ง และปุ่มเลขชั้นมุมขวาบนเพื่อเปลี่ยนชั้น อ่านวิธีตรวจเส้นทางและบันทึกมุมกล้องได้ใน [คู่มือทัวร์สี่ชั้น](Docs/FOUR_FLOOR_TOUR.md)

## ทดลองต้นแบบรุ่นก่อนบน Windows

ดาวน์โหลด [Windows x64 Prototype ZIP](https://github.com/DaybreakList/VR-Thammasat-University-Engineering-Faculty-Tour/releases/download/prototype-windows-2026-10-25/VR_TSE_Virtual_Tour_Windows_x64_2026-10-25.zip)
หรือดูรายละเอียดและ checksum ที่หน้า [Release](https://github.com/DaybreakList/VR-Thammasat-University-Engineering-Faculty-Tour/releases/tag/prototype-windows-2026-10-25)
แตกไฟล์ทั้งหมดไว้ในโฟลเดอร์เดียวกัน แล้วเปิด `VR_TSE_Virtual_Tour.exe`
ไม่ต้องติดตั้ง Unity เพื่อทดลองเล่น และต้องเก็บโฟลเดอร์ `_Data` กับไฟล์ DLL ที่แนบไว้คู่กับ EXE
อ่านวิธีควบคุมเพิ่มเติมใน [คู่มือทดลอง](Docs/TESTING.md) กด `Alt+F4` เพื่อออก

## Dashboard ตัวอย่าง VR Open House Live

ทดลอง [Dashboard ของ Room 301](Demos/vr-open-house-live/README.md) พร้อมปุ่มสถานะกิจกรรม ตาราง แผนผัง P04 ประวัติ CSV และแผงข้อมูล VR แบบจำลอง
ดาวน์โหลด [ชุดเดโม ZIP](Demos/VR_Open_House_Live_Room301_Demo.zip) แตกไฟล์แล้วเปิด `dist/index.html` ด้วยเว็บเบราว์เซอร์
ข้อมูลทั้งหมดเป็นข้อมูลจำลอง ยังไม่เชื่อม ESP32, API หรือ Unity/Pico จริง อ่าน [คู่มือพรีเซนต์และแผนพัฒนาต่อ](Docs/OPEN_HOUSE_LIVE.md)

## ฟีเจอร์ของต้นแบบ Floor3Prototype

- เส้นทางภาพ 360 จำลอง 10 จุด เชื่อมเป็นวงสี่เหลี่ยม เดินผ่าน Hotspot ได้ทั้งสองทิศทาง
- แผนที่แสดงตำแหน่งและเส้นทาง โดยเลือกจุดหมายจากตำแหน่งปัจจุบันได้
- เมนู MAP, DESTINATIONS, CANCEL ROUTE, HOME และ HELP
- ห้อง 301 แบบ 3D สำหรับทดลอง Teleport และกลับสู่ทางเดิน
- รองรับ XR Device Simulator บนคอม และผู้ใช้ยืนยันว่าทดสอบ Prototype บน Windows และ Pico 4 ผ่านแล้ว


## เปิดโปรเจกต์สำหรับทีม

1. Clone Repository นี้ แล้วเปิดโฟลเดอร์ `My project` ผ่าน Unity Hub
2. ใช้ Unity **6000.5.9f1** และเปิดใช้งาน Unity Personal ของผู้พัฒนาแต่ละคน
3. รอ Package Manager ดาวน์โหลด Dependencies และ Import ให้เสร็จ
4. เปิด `Assets/Scenes/Floor1.unity` แล้วกด Play เพื่อทดสอบทัวร์ภาพจริงทั้งสี่ชั้น
5. ขณะใช้ Simulator ต้องเลือกควบคุม Controller ก่อน จึงใช้ Ray ชี้ปุ่มและกด Trigger ได้

การเปิดครั้งแรกอาจใช้เวลาหลายนาทีและต้องใช้อินเทอร์เน็ต
โฟลเดอร์ `Library` และไฟล์โครงการของ IDE จะถูกสร้างใหม่โดย Unity

## โครงสร้าง

```text
My project/
  Assets/          สคริปต์ ฉาก ภาพ โมเดล Material และไฟล์ .meta
  Packages/        รายการแพ็กเกจและ PICO SDK ฉบับแก้ความเข้ากันได้
  ProjectSettings/ การตั้งค่า Unity และ XR
Docs/              คู่มือทีม วิธีทดลอง และสถานะโครงการ
Demos/             Dashboard Open House Live แบบข้อมูลจำลอง พร้อมชุด ZIP
SourceAssets/Licenses/ ใบอนุญาต Asset ที่นำมาใช้
Lab_Exercise/      งานแลปเดิมของทีม
Lab_Instra360/     งานทดลองกล้องเดิมของทีม
```

ต้องเก็บไฟล์ `.meta` คู่กับ Assets และเก็บแพ็กเกจ
`My project/Packages/com.unity.xr.openxr.picoxr` ไว้ด้วย เพราะมีการแก้ไข SDK สำหรับ Unity รุ่นนี้
รายละเอียดอยู่ใน `LOCAL_PATCHES.md` ภายในแพ็กเกจ

## คู่มือและความคืบหน้า

- [เนื้อหาพรีเซนต์ภาษาไทยสำหรับทำสไลด์ พร้อมลำดับเดโม 90 วินาที](Docs/TOUR_PRESENTATION_TH.md)
- [คู่มือพัฒนาและ Build](Docs/DEVELOPMENT.md)
- [วิธีทดลองและรายการทดสอบ](Docs/TESTING.md)
- [สรุปสถานะโครงการ](Docs/PROJECT_STATUS.md)
- [คู่มือ Dashboard และแผนพรีเซนต์ Open House Live](Docs/OPEN_HOUSE_LIVE.md)
- [ผังเส้นทาง 10 จุด](RECTANGULAR_LOOP.md)
- [การปรับประสิทธิภาพและผลตรวจ](OPTIMIZATION_REPORT.md)
- [เครดิตและแหล่งที่มาของ Asset](CREDITS.md)
