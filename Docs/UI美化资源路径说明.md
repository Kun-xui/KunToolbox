# UI 美化资源路径说明

## 程序本体图标

```text
Assets/AppIcons/app.ico
```

用途：

- EXE 图标
- 窗口左上角图标
- 任务栏图标

如果要替换程序图标，直接替换这个文件，文件名保持 `app.ico`。

## 左侧分类图标

```text
Assets/CategoryIcons/all.ico
Assets/CategoryIcons/hardware_info.ico
Assets/CategoryIcons/web.ico
Assets/CategoryIcons/store.ico
Assets/CategoryIcons/game.ico
Assets/CategoryIcons/hardware_tools.ico
Assets/CategoryIcons/custom.ico
Assets/CategoryIcons/other.ico
```

用途：

- 左侧分类栏按钮图标

建议保持 16/24/32/48/64/128 多尺寸 ico。

## 工具卡片默认图标

```text
Assets/DefaultIcons/default_exe.png
Assets/DefaultIcons/default_web.png
Assets/DefaultIcons/default_image.png
Assets/DefaultIcons/default_file.png
```

用途：

- 工具没有图标时的默认显示图标

## 全局背景图

```text
Assets/Backgrounds/default_background.png
```

设置中选择的背景会复制到：

```text
Assets/Backgrounds/
```

## UI 色调建议

当前采用粉白半透明：

- 左侧栏：#66FFFFFF
- 左侧按钮：默认 #BFFFFFFF，选中 #EEDDEEFF
- 顶部栏：#55FFFFFF
- 工具卡片：#DDFFFFFF
- 边框：#E8C9D4
- 主文字：#4A2E36 / #6A3F4B
