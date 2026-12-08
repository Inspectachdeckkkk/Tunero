# 复制到新账户

## 摘要
将你开启的每用户优化项写入 Default 配置文件，使之后新建的账户在初始时即带有这些设置。已存在的账户则保留其各自原有的设置。

## 工作原理
Windows 将 Default 配置文件作为每个新账户的模板 [1]。Tunero 会像 Microsoft 手动步骤中的“加载配置单元”操作一样 [1][3]，将其注册表配置单元（C:\Users\Default\NTUSER.DAT）加载到 HKEY_USERS 下，写入你的优化项对应的键值，然后再将其卸载。只有完全由当前账户注册表值构成的优化项才会一并写入：同时需要调用 Windows 接口或更改整台电脑的优化项无法完整复制，因此不会包含。系统会保留原始值，在“更改记录”页面点击“撤销”即可将其还原。

## 为什么可能有帮助
重装系统后或在家庭共用电脑上，新建账户可以直接获得相同的文件资源管理器、任务栏和隐私设置，无需在登录该账户后逐个重新开启每个优化项。

## 依据
这不会带来速度提升，主要作用是节省配置工作量。虚拟机测试显示，新建的本地账户在首次启动时即应用了复制过去的设置值。

## 权衡与风险
Microsoft 将配合 CopyProfile 使用 Sysprep 列为为映像准备 Default 配置文件的受支持方式 [2]；向配置单元写入单个键值对应的是其 CopyProfile 文档页面中展示的手动操作步骤 [1]。Windows 会在新账户首次登录时重置部分设置，并将受每用户哈希保护的设置（例如默认应用）视为无效并予以重置 [1]。之后在你的当前账户中撤销某项优化，并不会更改 Default 配置文件：如需还原，请撤销此项更改。

## 何时不应使用
如果电脑上只有你自己登录，或者你希望新账户以 Windows 默认设置启动，请勿使用。在企业或组织环境中，Default 配置文件通常通过系统映像或组策略进行管理。

## 来源
1. https://learn.microsoft.com/en-us/windows-hardware/manufacture/desktop/customize-the-default-user-profile-by-using-copyprofile
2. https://learn.microsoft.com/en-us/troubleshoot/windows-client/setup-upgrade-and-drivers/customize-default-local-user-profile
3. https://learn.microsoft.com/en-us/windows/win32/api/winreg/nf-winreg-regloadkeyw
