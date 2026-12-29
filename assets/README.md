# 素材与授权

## 代码和原始图像分开管理

老吴的猫官方的猫咪图集、礼物图集和应用图标仅供本项目使用，版权和其他相关权利由相应权利人保留。可以在本项目中为运行、编译、测试和维护使用这些图片。未经权利人另行许可，不得将这些图片另作他用或作为素材包再分发。开发独立项目时请使用自己有权使用的图像。

仓库内的源代码按根目录的 GPLv3 发布。官方 PNG、LWSKIN 和 ICO 文件未包含在本源码仓库中。素材说明仅涉及上述外部图像，不限制对 GPL 程序代码的使用。代码绘制的装饰和特效随代码一同开放。

## 恢复官方参考素材

从项目根目录选择以下方式之一，使用原版 8.6.0 安装包。

```powershell
.\Restore-Assets.ps1 -InstallerPath '.\LaoWuCat-Setup-8.6.0.exe'
# 或从 GitHub 取得同一个发行包
.\Restore-Assets.ps1 -Download
```

官方安装包 SHA-256 为 `7F702DC5BC5F93E543B4C7C6D2D2F1F33DCF4665E95FDE2C0763055125EA64CE`。脚本用 [签名快照](release-8.6.0.json) 和内置公钥校验包，使用 .NET 反射只读模式提取 34 张 PNG、37 张 LWSKIN 图集和 1 个 ICO，依据 [文件表](resources.json) 逐个核对。素材目录已在 Git 忽略列表中。不要把重新编译生成的安装包用作参考安装包。

## 使用自己的素材

- `breeds/` 下的 30 款原有猫咪使用透明 PNG，37 款猫咪以 `.lwskin` 保存。每张按 4 行 4 列排布，包含坐姿、歪头、眨眼、行走、站立、炸毛、趴下、睡觉、举爪、进食与叼物等动作。
- 新猫咪可直接使用恢复出的 `.lwskin` 文件，也可以提供同名透明 PNG，构建时优先打包自备 PNG。`tools/PackSkins.cs` 保持图集宽高，用 Windows 系统 JPEG 编码保存颜色，向边缘延展颜色，滤除极低透明度的底噪，再将透明通道量化为 9 级并压缩。从 8.6.0 起，[打包优化器](../tools/OptimizeSkinJpeg.cs)在构建时重排 JPEG 熵编码，保留量化系数和透明通道。解码见 [SkinTexture.cs](../app/SkinTexture.cs)。
- `original/` 下有 `cat.png`、`look.png`、`gifts.png` 和 `walk.png`。前两者为 2 × 2，后两者为 3 × 3。
- `app.ico` 是 Windows 应用图标。布局数据 `frames.txt` 每行依次保存帧名、左边界、上边界、宽和高。制作不同尺寸的图集时可用 [Frames.cs](../tools/Frames.cs) 重新计算坐标，并在 [WearFit.cs](../app/WearFit.cs) 校准头饰和领饰位置。
- 构建时可以直接使用这些目录下的自有图片，不需要运行恢复脚本。文件表里的校验值仅用于恢复官方参考文件。
