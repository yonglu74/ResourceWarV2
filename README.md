# ResourceWarV2 项目配置说明

## 脚本已上传到项目

以下脚本已上传到 `Assets/Scripts/` 目录：

1. `GameManager/GameManager.cs` - 游戏主控制器
2. `MapManager/MapManager.cs` - 地图管理器
3. `ResourcePoint/ResourcePoint.cs` - 资源点单体脚本
4. `ResourcePointManager/ResourcePointManager.cs` - 资源点管理器

## 需要在 Unity Editor 中完成的操作

### 1. 创建场景对象

在 `SampleScene` 场景中创建以下空对象：

1. **GameManager**
   - 创建空对象，命名为 "GameManager"
   - 添加 `GameManager` 组件

2. **MapManager**
   - 创建空对象，命名为 "MapManager"
   - 添加 `MapManager` 组件
   - 配置：
     - Map Size: 10000
     - Cell Size: 1
     - Show Boundary: true

3. **ResourcePointManager**
   - 创建空对象，命名为 "ResourcePointManager"
   - 添加 `ResourcePointManager` 组件
   - 配置：
     - Resource Point Count: 100
     - Auto Generate On Start: true

### 2. 配置相机

将 Main Camera 设置为：
- Position: (0, 0, -10)
- Orthographic Size: 100（初始能看到大范围）
- Background: 黑色或深蓝色

### 3. 运行游戏

点击 Play 按钮，应该能看到：
- 10km x 10km 的红色边界框
- 100 个随机分布的资源点（黄色=金矿，黑色=石油，绿色=粮田）
- Console 中显示生成信息

## 相机控制

后续会添加 `CameraController` 脚本，实现：
- 鼠标拖拽平移
- 滚轮缩放
- 限制在地图边界内
