# Google Chrome：关闭基于 URL 的数据收集

## 摘要
Chrome 不再将你访问的网页地址发送给 Google 以改进搜索和浏览体验。

## 工作原理
将策略 UrlKeyedAnonymizedDataCollectionEnabled 设为关闭后，Chrome 不会进行基于 URL 的匿名数据收集（否则会将已访问网页的 URL 发送给 Google）[1]。即使在未加入域的电脑上，Chrome 也会从 HKLM\SOFTWARE\Policies\Google\Chrome 读取该策略 [2]。

## 为什么可能有帮助
你打开的网页不会因此用途上报给 Google。它既不改变帧率，也不改变延迟。

## 依据
这是一项有文档记录的 Chrome 策略 [1]。

## 权衡与风险
Chrome 的“使搜索和浏览更出色”设置将处于关闭并锁定状态。由于这些属于策略设置，Chrome 会显示“由你的组织管理”，且相应设置会被锁定。“撤销”可移除这些策略。

## 何时不应使用
如果你希望向 Google 共享此数据。

## 来源
1. https://chromeenterprise.google/policies/#UrlKeyedAnonymizedDataCollectionEnabled
2. https://support.google.com/chrome/a/answer/9131254?hl=en
