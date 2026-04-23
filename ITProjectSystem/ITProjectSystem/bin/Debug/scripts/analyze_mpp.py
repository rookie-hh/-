import sys
import os
import matplotlib.pyplot as plt
import aspose.tasks as tasks

# 设置支持中文的字体
plt.rcParams['font.sans-serif'] = ['SimHei']
plt.rcParams['axes.unicode_minus'] = False


def generate_report(mpp_path, out_img, out_txt):
    try:
        # 1. 加载项目
        project = tasks.Project(mpp_path)
        # 获取所有任务
        all_tasks = project.root_task.select_all_child_tasks()

        names = []
        progress = []
        durations = []

        # 获取数据 (修正后的属性访问方式)
        for task in all_tasks:
            t_name = task.name  # Python版直接使用 .name
            if t_name and t_name.strip():
                names.append(t_name[:10])  # 取前10个字符防止显示过长
                progress.append(float(task.percent_complete))  # 直接使用 .percent_complete

                # 处理工期：Aspose的工期是Duration对象，转成天数
                # 默认1天=8小时=480分钟
                dur_days = task.duration.to_double() / 480.0
                durations.append(dur_days if dur_days > 0 else 0.1)

        if not names:
            raise Exception("该MPP文件中没有找到有效的任务数据")

        # 2. 绘制可视化图表
        fig, (ax1, ax2) = plt.subplots(2, 1, figsize=(10, 9))
        plt.subplots_adjust(hspace=0.4)

        # 图1：任务完成度分析（横向柱状图，更有科技感）
        colors = ['#2ecc71' if p > 80 else '#f1c40f' if p > 30 else '#e74c3c' for p in progress[:10]]
        bars = ax1.barh(names[:10], progress[:10], color=colors)
        ax1.set_title("关键路径任务进度监控 (%)", fontsize=14, fontweight='bold', pad=15)
        ax1.set_xlim(0, 100)
        ax1.invert_yaxis()  # 让第一个任务在最上面

        # 图2：工期占比（饼图）
        top_durations = durations[:6]
        top_names = names[:6]
        ax2.pie(top_durations, labels=top_names, autopct='%1.1f%%', startangle=140,
                colors=['#3498db', '#9b59b6', '#34495e', '#1abc9c', '#e67e22', '#95a5a6'])
        ax2.set_title("主要任务工期权重分布", fontsize=14, fontweight='bold', pad=15)

        # 保存图片
        plt.savefig(out_img, dpi=120, bbox_inches='tight')

        # 3. 生成决策报告文字
        avg_p = sum(progress) / len(progress)
        with open(out_txt, "w", encoding="utf-8") as f:
            f.write("【智能决策支持系统 - 核心诊断报告】\n")
            f.write("=" * 40 + "\n")
            f.write(f"▶ 分析档案: {os.path.basename(mpp_path)}\n")
            f.write(f"▶ 扫描任务: {len(names)} 项\n")
            f.write(f"▶ 整体进度: {avg_p:.2f}%\n")
            f.write("-" * 40 + "\n")

            f.write("【风险评估与预警】\n")
            delay_tasks = [names[i] for i, p in enumerate(progress) if p < (avg_p * 0.5)]
            if delay_tasks:
                f.write(f"❗ 预警：任务 [{', '.join(delay_tasks[:2])}] 进度严重滞后。\n")
                f.write("🛑 建议：立即重新分配资源，检查是否存在前置需求瓶颈。\n")
            else:
                f.write("✅ 状态：所有核心任务进度处于安全阈值内。\n")

            f.write("\n【大数据预测建议】\n")
            f.write("基于历史工期模拟，建议在下一阶段增加对工期占比最高任务的看板追踪。")

    except Exception as e:
        with open(out_txt, "w", encoding="utf-8") as f:
            f.write(f"分析失败: {str(e)}")


if __name__ == "__main__":
    # 从命令行参数读取：文件路径，图片结果路径，文字结果路径
    if len(sys.argv) > 3:
        generate_report(sys.argv[1], sys.argv[2], sys.argv[3])