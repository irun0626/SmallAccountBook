# 小管家记账本（SmallAccountBook）
一个基于 C# WinForms + SQLite 开发的轻量级个人记账管理系统，支持日常收支记录、分类管理、月度统计、图表分析、个性化设置以及数据库备份与恢复。

本项目以桌面应用开发练手为目标，采用 WinForms 作为交互界面，SQLite 实现本地数据持久化，Service 层封装业务逻辑，完整覆盖需求分析、数据库设计、界面开发、业务功能实现的开发流程。

---

## 一、项目介绍
### 1.1 项目背景
日常生活中，我们经常需要记录工资收入、餐饮支出、交通、购物等收支。为了方便管理个人财务，本项目实现一款轻量级桌面记账软件，用来记录账目、管理收支分类，并通过统计图表直观查看每月收入、支出与结余。
系统采用本地 SQLite 数据库存储，无需额外部署数据库服务，适合个人使用，也适合学习 C# WinForms 桌面开发。

### 1.2 项目目标
- ✅ 支持收入、支出账目新增、修改、删除、条件查询
- ✅ 独立管理收入分类、支出分类
- ✅ 月度收支、结余统计
- ✅ 图表展示各分类收支占比
- ✅ 默认记账类型、默认分类、默认统计月份自定义
- ✅ 数据库备份、恢复，防止数据丢失
- ✅ 分层架构，提升代码可维护性、可扩展性

---

## 二、技术栈
| 项目 | 说明 |
| ---- | ---- |
| 开发语言 | C# |
| 开发框架 | .NET Framework 4.8 |
| UI | Windows Forms |
| 数据库 | SQLite |
| SQLite驱动 | System.Data.SQLite 2.0.4 |
| 数据访问 | ADO.NET |
| 表格组件 | DataGridView |
| 图表组件 | `System.Windows.Forms.DataVisualization.Charting` |
| 开发工具 | Visual Studio |
| 运行平台 | Windows x64 |

> 核心技术点：WinForms UserControl、面向对象、ADO.NET、参数化SQL、LINQ、decimal金额精度处理、SQLite、Chart图表绑定

---

## 三、功能模块
### 3.1 首页（Home）
首页展示选定月份财务总览
- 本月总收入、总支出、结余展示
- 收支对比柱状图
- 近期账目列表
- 月份切换、手动刷新

### 3.2 账目管理（Transactions）
收支记录管理
- 新增/编辑/删除账目
- 按收支类型、分类、日期范围筛选查询
- 列表展示分类、金额、日期、备注
- 编辑时自动回显原有数据
> 金额数据库以**分**存储，避免浮点数精度丢失

### 3.3 分类管理（Categories）
收支分类维护
- 收入/支出分类筛选
- 新增、编辑分类名称
- 分类停用（软删除）
- 同类型分类名校验防重复
> 停用分类不会删除历史账目，保证旧数据关联正常

### 3.4 统计分析（Statistics）
收支数据分析
- 按年、按月查询统计
- 月度收支汇总、结余计算
- 收入饼图、支出饼图，直观查看消费结构

### 3.5 系统设置（Settings）
个性化配置与数据库管理
- 默认记账类型、默认分类、默认统计月份设置
- 配置保存/重置
- 查看数据库路径
- 数据库备份、数据库恢复

---

## 四、项目架构
采用分层结构，分离界面、业务、数据访问
```
SmallAccountBook
├── Forms                # 界面层（窗体、用户控件）
│   ├── Form1
│   ├── HomeControl
│   ├── TransactionControl
│   ├── StatisticsControl
│   ├── CategoryControl
│   ├── SettingsControl
│   ├── AddTransactionForm
│   ├── AddCategoryForm
│   └── EditCategoryForm
├── Models               # 实体模型
│   ├── Transaction
│   ├── Category
│   ├── StatisticsSummary
│   └── CategoryStatistics
├── Services             # 业务逻辑层
│   ├── TransactionService
│   ├── CategoryService
│   ├── StatisticsService
│   └── SettingsService
├── Data                 # 数据连接工厂
│   └── DbConnectionFactory
└── Database             # SQLite数据库文件目录
    └── SmallAccountBook.db
```

### 分层职责
- **Forms 界面层**：展示UI、接收用户输入、响应事件、调用Service、刷新界面
- **Models 实体层**：定义业务实体，承载数据
- **Services 业务层**：封装CRUD、统计、校验等业务规则
- **Data 连接层**：统一管理SQLite连接，复用连接逻辑

---

## 五、数据库设计
共3张核心表
### 5.1 Categories 分类表
| 字段 | 类型 | 说明 |
| ---- | ---- | ---- |
| Id | INTEGER | 主键自增 |
| Name | TEXT | 分类名称 |
| Type | TEXT | 类型：Income收入 / Expense支出 |
| IsActive | INTEGER | 启用状态：1启用，0停用 |

### 5.2 Transactions 账目表
| 字段 | 类型 | 说明 |
| ---- | ---- | ---- |
| Id | INTEGER | 主键自增 |
| Type | TEXT | 收支类型 |
| Amount | INTEGER | 金额，单位：分 |
| CategoryId | INTEGER | 关联分类Id |
| RecordDate | TEXT | 记账日期 |
| Remark | TEXT | 备注 |
| CreatedAt | TEXT | 创建时间 |

> 金额示例：12.50元 → 存入1250；100元 → 存入10000
> 读取时除以100转为decimal元，规避浮点精度问题

### 5.3 Settings 系统设置表
| 字段 | 类型 | 说明 |
| ---- | ---- | ---- |
| Key | TEXT | 设置项Key（主键） |
| Value | TEXT | 设置值 |

预置配置项：
- `DefaultType`：默认收支类型
- `DefaultCategoryId`：默认分类ID
- `DefaultMonth`：默认统计月份

---

## 六、核心业务逻辑
1. **账目CRUD**：TransactionService封装增删改查，全部使用参数化SQL，防止SQL注入
2. **金额转换**：前端decimal输入 → 乘以100转为long（分）入库；读取时 ÷100 转回decimal
3. **分类软停用**：不删除记录，仅标记IsActive；新增账目只能选启用分类，历史账目保留原有停用分类关联
4. **统计查询**：SUM、CASE WHEN、GROUP BY聚合查询，COALESCE处理空结果
5. **数据库资源管理**：using包裹连接、Command，自动释放资源

---

## 七、运行说明
### 7.1 环境要求
- Windows
- .NET Framework 4.8
- Visual Studio
- x64平台

### 7.2 部署步骤
```bash
git clone [https://github.com/irun0626/SmallAccountBook.git](https://github.com/irun0626/SmallAccountBook.git)
```
1. 用Visual Studio打开解决方案 `SmallAccountBook.slnx`
2. NuGet还原依赖 `System.Data.SQLite`
3. 项目平台目标设置为 `x64`
4. 确认Database目录数据库文件路径
5. 编译运行
> 首次运行如果不存在数据库文件，需要执行初始化建表逻辑

---

## 八、项目知识点
本项目覆盖WinForms桌面开发常用技能：
- C# 面向对象、集合、LINQ、异常处理
- WinForms UserControl自定义控件、事件绑定
- DataGridView、ComboBox数据绑定
- SQLite参数化查询、多表JOIN、聚合分组
- Chart图表动态绑定
- Service业务分层封装
- 文件操作、数据库备份恢复

---

## 九、后续优化方向
- 账目分页查询
- 导出Excel/CSV
- 程序启动自动初始化数据库（不存在则自动建表）
- 备份文件校验、恢复前置安全校验
- 完善全局异常捕获、日志输出
- DAL层进一步解耦
- 增加年度趋势分析
- UI美化优化

---

## 十、项目总结
SmallAccountBook 是一套完整的C# WinForms + SQLite练手项目。
从需求梳理、表结构设计、分层编码、业务校验到图表统计、数据备份，完整复刻桌面业务系统开发流程。
适合作为C#桌面开发入门项目，其中分层、数据访问、业务校验思路，也可以迁移到工业上位机开发场景。

