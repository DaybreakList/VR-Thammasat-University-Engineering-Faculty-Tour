# ติดตั้งและทดลองทัวร์สี่ชั้น

ผู้ที่มี APK สำหรับแว่นหรือ ZIP สำหรับ Windows สามารถติดตั้งและเล่นได้โดยไม่ต้องติดตั้ง Unity หรือดาวน์โหลดซอร์สโค้ด

## PICO 4

ใช้แว่น PICO 4 พร้อมคอนโทรลเลอร์ คอมพิวเตอร์ Windows และสาย USB ที่ส่งข้อมูลได้ ตัวอย่างคำสั่งด้านล่างใช้ PowerShell

### 1. เตรียมไฟล์บนคอม

1. [ดาวน์โหลด APK สี่ชั้นสำหรับ PICO 4](https://github.com/DaybreakList/VR-Thammasat-University-Engineering-Faculty-Tour/releases/download/pico4-four-floors-42176ba/VR_TSE_Four_Floor_Tour_PICO4_42176ba.apk) ขนาด 303,065,260 ไบต์ เก็บไว้ใน Downloads หาก [สร้าง APK เอง](DEVELOPMENT.md#build-pico-4) ให้แก้ชื่อและพาธในคำสั่งให้ตรงกับไฟล์ที่สร้าง
2. ดาวน์โหลด [Android SDK Platform-Tools สำหรับ Windows](https://developer.android.com/tools/releases/platform-tools) แตก ZIP แล้วเปิดโฟลเดอร์ที่มี `adb.exe` ถ้ามี Android SDK อยู่แล้ว ใช้โฟลเดอร์ `platform-tools` เดิมได้
3. คลิกแถบที่อยู่ใน File Explorer พิมพ์ `powershell` แล้วกด Enter ถ้าเก็บไฟล์ที่อื่น ให้แก้บรรทัดแรกเป็นพาธ APK ที่ดาวน์โหลด

```powershell
$apk = "$env:USERPROFILE\Downloads\VR_TSE_Four_Floor_Tour_PICO4_42176ba.apk"
Get-FileHash -Algorithm SHA256 -LiteralPath $apk
```

ค่า SHA-256 ของไฟล์ที่ทีมสร้างจาก 42176ba คือ `438d7e7a487c80ab073967c518547a160a3afa648369302b5bf9b1e8cdece0da` ตัวพิมพ์ใหญ่และเล็กให้ค่าเดียวกัน หากไฟล์ที่ได้รับจากทีมมีค่าไม่ตรงให้ขอสำเนาใหม่ การ Build เองจะได้ค่าแตกต่างกัน

ทีมตรวจลายเซ็น Android Debug แบบ APK Signature Scheme v2, ไลบรารี ARM64 และฉากทั้งสี่ใน APK แล้ว ผลการสวมแว่นทดลองและค่า FPS ของรุ่นนี้ยังรอการทดสอบ

### 2. เชื่อมต่อแว่น

1. เปิดแว่นและลงชื่อเข้าใช้บัญชี PICO บนแว่น ไปที่ **Settings > General > About** กด **Software Version** ซ้ำจนเมนู **Developer** ปรากฏ
2. เปิด **Developer > USB Debug** ต่อสายเข้าคอม สวมแว่นแล้วยอมรับคำขอ USB debugging ของคอมที่ใช้ติดตั้ง
3. ใน PowerShell หน้าต่างเดิมตรวจว่าแว่นแสดงสถานะ `device` หากมีหลายอุปกรณ์ ให้ถอดเครื่องอื่นออกก่อน

```powershell
.\adb.exe devices
```

### 3. ติดตั้งหรืออัปเดต

```powershell
.\adb.exe install -r "$apk"
.\adb.exe shell pm path com.vrtse.virtualtour
```

เมื่อเห็น `Success` และพาธของแพ็กเกจ ให้เปิด **VR TSE Virtual Tour** จากคลังแอปบนแว่น หากหาไม่พบ ให้ดูหมวดแอปจากแหล่งภายนอก เช่น **Unknown** ชื่อเมนูอาจต่างกันตามรุ่นระบบ จากนั้นถอดสายได้

ตัวเลือก `-r` ใช้อัปเดตแอปเดิมที่ลงนามด้วยกุญแจเดียวกัน แอปรุ่นนี้ใช้ชื่อแพ็กเกจ `com.vrtse.virtualtour` หากเครื่องมีต้นแบบเดิม การติดตั้งสำเร็จจะอัปเดตแอปนั้น

## Windows x64

1. ดาวน์โหลด [ZIP สำหรับ Windows](https://github.com/DaybreakList/VR-Thammasat-University-Engineering-Faculty-Tour/releases/download/windows-x64-four-floors-bf487fc/VR_TSE_Four_Floor_Tour_Windows_x64_bf487fc.zip) คลิกขวา **Extract All** แล้วเปิด `VR_TSE_Virtual_Tour.exe` จากโฟลเดอร์ที่แตกแล้ว เก็บโฟลเดอร์ `_Data`, `MonoBleedingEdge` และ DLL ไว้คู่กับ EXE
2. คลิกหน้าต่างเกม ใช้แป้นพิมพ์ภาษาอังกฤษ ดูปุ่มที่ XR Device Simulator แสดง กด `Y` เพื่อควบคุมมือขวา หรือ `T` สำหรับมือซ้าย อีกวิธีคือกด Space ค้างเพื่อใช้มือขวาหรือ Shift ค้างเพื่อใช้มือซ้าย
3. เลื่อนเมาส์เพื่อเล็ง คลิกซ้ายแทน Trigger หากมือเลื่อนตำแหน่งแทนการหมุน ให้กด `R` เพื่อสลับโหมด ออกจากโปรแกรมด้วย `Alt+F4`

## เดินทัวร์และอ่านแผนที่

| สิ่งที่ต้องการทำ | วิธีใช้ | สิ่งที่จะเห็น |
|---|---|---|
| เดินจากจุดเริ่ม | ที่ Northwest Hall เล็งวงแหวนจนเห็นชื่อ North Hallway 1 แล้วกด Trigger | ภาพเปลี่ยนพร้อมมุมมองเมื่อมาถึงและวงแหวนชุดถัดไป |
| ย้อนกลับ | หันหาวงแหวนชื่อ Northwest Hall แล้วกด | กลับสู่โถงเดิม มุมกล้องขึ้นกับเส้นทางขาเข้า |
| ดูตำแหน่ง | ชี้ Map มุมซ้ายบนแล้วกด Trigger | หมุดส้มและชื่อด้านล่างระบุตำแหน่ง วงเล็กแสดงจุดชมอื่น กด Close เพื่อกลับ |
| เปลี่ยนชั้น | ชี้ปุ่มเลขชั้นมุมขวาบน เลื่อนลงไปเลือกชั้นและกด Trigger | ชั้น 3, 4, 7 เริ่มที่ West Elevator ชั้น 1 เริ่มที่ Northwest Hall รายการ Soon ยังเลือกไม่ได้ |

ลองเปิดแผนที่ก่อนและหลังเดินหนึ่งจุดเพื่อตรวจว่าหมุดย้ายตาม ชั้น 1 แสดงผังเส้นทาง ส่วนชั้น 3, 4 และ 7 มีผังห้องประกอบ ดู [เส้นทางทดสอบแต่ละชั้น](FOUR_FLOOR_TOUR.md)

## เมื่อพบปัญหา

| อาการ | แนวทางแก้ |
|---|---|
| ไม่พบคำสั่ง adb | เปิด PowerShell ในโฟลเดอร์ที่มี adb.exe แล้วใช้ `.\adb.exe` |
| รายการอุปกรณ์ว่างหรือขึ้น offline | ปลดล็อกแว่น ตรวจ USB Debug ลองเปลี่ยนสายหรือช่อง USB แล้วตรวจ devices อีกครั้ง |
| ขึ้น unauthorized | สวมแว่น ยืนยันสิทธิ์ให้คอมที่กำลังใช้ แล้วตรวจ devices ซ้ำ |
| INSTALL_FAILED_UPDATE_INCOMPATIBLE | ตรวจลายเซ็นกับผู้สร้าง APK หากจำเป็นต้องถอนรุ่นเดิม ให้สำรองข้อมูลก่อนเพราะการถอนจะลบข้อมูลแอปในเครื่อง |
| แอปยังเปิดทัวร์ 10 จุด | ตรวจว่าใช้ APK รุ่น 42176ba หรือ ZIP สี่ชั้น และการติดตั้ง APK ครั้งล่าสุดขึ้น Success |
| ชี้แล้วไม่วาร์ป | ปิดแผนที่ ตรวจว่าชื่อปลายทางปรากฏก่อนกด บนคอมให้เลือกควบคุมมือก่อน |

เมื่อแจ้งปัญหาให้ระบุอุปกรณ์ ชื่อไฟล์รุ่น ชั้น จุดเริ่มและปลายทาง พร้อมสิ่งที่เห็นจริง หากแอปบนแว่นปิดเอง ให้ต่อ USB แล้วใช้ `.\adb.exe logcat -d -s Unity AndroidRuntime > pico-tour-log.txt` ตรวจข้อมูลส่วนตัวก่อนแนบ Log

อ้างอิง [การเปิด Developer Mode ของ PICO](https://developer.picoxr.com/document/unity/set-up-the-development-environment/) และ [คำสั่ง Android Debug Bridge](https://developer.android.com/tools/adb)
