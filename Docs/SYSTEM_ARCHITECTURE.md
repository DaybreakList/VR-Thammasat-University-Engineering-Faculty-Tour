# System Architecture ของทัวร์สี่ชั้น

Unity ใช้หนึ่ง Scene ต่อชั้น ภายในชั้นเดียวกันผู้ใช้เดินด้วยการเลือกจุดถ่ายภาพ 360° ที่เชื่อมกัน เมื่อเลือกชั้นใหม่ Unity โหลด Scene ของชั้นนั้นและเริ่มที่จุดเริ่มต้นที่กำหนดไว้

## เมื่อผู้ใช้กดวงแหวน

```mermaid
flowchart LR
    XR["คอนโทรลเลอร์ผ่าน XR Interaction Toolkit"] -->|selectEntered| H["HotspotView"]
    H -->|ShowNode| T["TourManager"]
    D["TourNodeData และ TourNodeLink"] -->|ภาพ พิกัด และทิศ| T
    T -->|TryFadeThrough| F["ScreenFader"]
    F -->|ApplyNode| T
    T --> P["Skybox และ XR Origin"]
    T -->|RebuildHotspots| R["วงแหวนของจุดใหม่"]
    T -->|ShowLocation| U["FloorUIController"]
    T -->|NodeChanged| M["FloorMapView"]
    J["Layout3 / Layout4 / Layout7 JSON"] --> M
    S["FloorSelector"] -->|LoadSceneAsync| C["Scene ของชั้นที่เลือก"]
    C -->|Start| T
```

### ตัวอย่างจากหน้าห้อง 302 ไปหน้าห้อง 301

1. ที่จุด 302 มีทางไป 301 และ 303 ผู้ใช้เล็งวงแหวน 301 แล้วกดเลือก `HotspotView.OnSelected` ส่งโหนดปลายทางให้ `TourManager.ShowNode`
2. ตัวควบคุมตรวจว่าโหนดมีภาพและไม่ได้อยู่ระหว่างเปลี่ยนจุด หากมี ScreenFader ระบบจะเปลี่ยนจุดระหว่างที่หน้าจอเฟด
3. `ApplyNode` เก็บ 302 เป็น `ArrivalSource` ตั้ง 301 เป็น `CurrentNode` แล้วอ่านมุมจากเส้นทาง 302 ไป 301 หากมีมุมที่บันทึกไว้ ระบบหมุน XR Origin รอบกล้องตามแนวราบ
4. Unity เปลี่ยน Skybox เป็นภาพหน้า 301 และจัดวงแหวนตามทางออกของ 301 ซึ่งมีทางเดียวกลับไป 302
5. `NodeChanged` แจ้งจุดใหม่ให้แผนที่ หากปิดแผนที่อยู่ เมื่อเปิดอีกครั้งระบบอ่าน CurrentNode เพื่อแสดงหมุดและชื่อปัจจุบัน

## ข้อมูลที่กำหนดพฤติกรรม

| สิ่งที่ทีมกำหนด | เก็บที่ไหน | ผลต่อผู้ใช้ |
|---|---|---|
| จุดภาพ | `TourNodeData` เป็น ScriptableObject ใน `Assets/Data/FloorN` | nodeId ระบุจุด, displayName เป็นชื่อ, panoramaMaterial อ้างถึงภาพ, mapPosition ระบุตำแหน่งบนแผนที่ |
| ทางออก | `outgoingLinks` ของแต่ละจุดเก็บรายการ `TourNodeLink` | targetNode ระบุจุดหมาย localDirection กำหนดทิศวงแหวน และ arrivalHeading กำหนดมุมเมื่อถึง |
| พื้นแผนที่ | `Assets/Resources/FloorPlans/LayoutN.json` | กำหนดรูปทรงและชื่อห้องของชั้น 3, 4, 7 ชั้น 1 แสดงเฉพาะเส้นทาง |
| ชั้นที่เปิดให้เล่น | `EditorBuildSettings` และ `floorNumber` ใน Scene | FloorSelector ตรวจว่าฉาก FloorN โหลดได้ก่อนเปิดปุ่มให้เลือก |

**หนึ่งคู่เส้นทางใช้สองลิงก์** เช่น 301 ไป 302 และ 302 ไป 301 แต่ละขาเก็บทิศแยกกัน จึงตั้งมุมเมื่อมาถึง 302 จาก 301 ให้ต่างจากตอนมาจาก 303 ได้ ทั้งสี่ชั้นมี 55 จุดและ 56 คู่เส้นทาง การเปลี่ยนชั้นผ่านเมนูอยู่นอกการนับนี้

## เปิดดูโค้ดและแก้ไขให้ตรงจุด

| งาน | ไฟล์หลัก |
|---|---|
| ดูตัวอย่างข้อมูลจุด 302 และโครงสร้าง C# | [F3-302.asset](../My%20project/Assets/Data/Floor3/F3-302.asset) และ [TourNodeData.cs](../My%20project/Assets/Scripts/Tour/TourNodeData.cs) |
| ปรับการเล็งและชื่อปลายทาง | [HotspotView.cs](../My%20project/Assets/Scripts/Tour/HotspotView.cs) |
| ตรวจการเปลี่ยนภาพ มุมกล้อง และวงแหวน | [TourManager.cs](../My%20project/Assets/Scripts/Tour/TourManager.cs) และ [ScreenFader.cs](../My%20project/Assets/Scripts/UI/ScreenFader.cs) |
| ปรับผังห้องและจุดเลี้ยวของเส้น | [FloorMapView.cs](../My%20project/Assets/Scripts/UI/FloorMapView.cs) และ [ตัวอย่างผังชั้น 3](../My%20project/Assets/Resources/FloorPlans/Layout3.json) |
| เปลี่ยนเมนูชั้น | [FloorSelector.cs](../My%20project/Assets/Scripts/UI/FloorSelector.cs) |
| ตั้งทิศใน Editor | [F8 สำหรับตำแหน่งวงแหวน](../My%20project/Assets/Editor/HotspotDirectionEditor.cs) และ [F9 สำหรับมุมหลังวาร์ป](../My%20project/Assets/Editor/TourManagerEditor.cs) |
| ตั้งค่า Build สำหรับแว่น | [VRTSEPico4Build.cs](../My%20project/Assets/Editor/VRTSEPico4Build.cs) และ [VRTSEMobileSceneOptimization.cs](../My%20project/Assets/Editor/VRTSEMobileSceneOptimization.cs) |

## ประสิทธิภาพและการขยายระบบ

- TourManager เก็บวงแหวนไว้ใช้ซ้ำและสร้างเพิ่มเมื่อทางออกมีมากกว่าจำนวนที่มีอยู่ ปิดการเดินแบบอิสระเพื่อให้ภาพและจุดวาร์ปอิงตำแหน่งกล้องที่ถ่ายภาพ
- เมื่อเปิดแผนที่ครั้งแรก FloorMapView ไล่ตามลิงก์จากจุดปัจจุบัน วาดเส้นระหว่างคู่จุดครั้งเดียว และเก็บผังไว้ใช้ตลอดฉาก ชิ้นส่วนตกแต่งข้ามการตรวจจับ Ray ส่วนปุ่มยังรับคำสั่ง
- ขั้นตอน Build Android นำ XR Device Simulator ออกจากสำเนาฉากสำหรับแว่น ส่วน Windows และ Editor ใช้ Simulator เพื่อทดสอบด้วยเมาส์และคีย์บอร์ด
- เมื่อต้องการเพิ่มชั้น ให้สร้าง FloorN และระบุ startNode กับ floorNumber ให้ตรงกัน ใส่ภาพ Material และโหนด เชื่อมทางไปกลับ เพิ่ม LayoutN.json หากมีผังห้อง เปิดฉากใน Build Settings และเพิ่มชื่อฉากในตัวกรองของ VRTSEMobileSceneOptimization ก่อนทดสอบจริง

ระบบนำทางอัตโนมัติของ Floor3Prototype และ [Dashboard ห้อง 301](OPEN_HOUSE_LIVE.md) เป็นงานทดลองแยกจากเส้นทางในรุ่นสี่ชั้น
