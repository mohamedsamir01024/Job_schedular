# 🎯 Job Scheduler Simulator (Operating Systems Project)

This project is a **Job Scheduler Simulator** built for our Operating Systems course.  
It demonstrates how different **CPU scheduling algorithms** work in practice through simulation, visualization, and comparison.

---

## 📌 Project Overview
In an operating system, the **CPU Scheduler** decides the order in which processes run on the CPU.  
This project simulates different scheduling algorithms, allowing us to compare their performance in terms of **waiting time, turnaround time, and CPU utilization**.

The project provides:
- 📊 Clear comparison between algorithms  
- 🔄 Step-by-step simulation of process execution  
- 📈 Metrics (waiting time, turnaround time, response time)  

---

## ⚙️ Implemented Scheduling Algorithms
We implemented and simulated the following CPU scheduling algorithms:

1. **First-Come, First-Served (FCFS)**  
   - Non-preemptive  
   - Processes are executed in the order they arrive  

2. **Shortest Job Next (SJN / SJF - Shortest Job First)**  
   - Can be preemptive or non-preemptive  
   - Chooses the process with the shortest burst time  

3. **Round Robin (RR)**  
   - Preemptive  
   - Each process gets a fixed **time quantum** in cyclic order  

4. **Priority Scheduling**  
   - Preemptive and non-preemptive variants  
   - Higher priority processes are executed first  

5. *(Optional, if implemented)* **Multilevel Queue Scheduling**  
   - Different queues for foreground/background jobs  

---

## 📊 Outputs & Results
For each algorithm, the simulator generates:
- **Gantt Chart** showing process execution timeline  
- **Average Waiting Time**  
- **Average Turnaround Time**  
- **Comparison Tables**  

Example Gantt Chart for Round Robin:  
| P1 | P2 | P3 | P1 | P2 | ...

---

## 🚀 How to Run

### 1️⃣ Clone the repository
```bash
git clone https://github.com/your-username/job-scheduler-simulator.git
cd job-scheduler-simulator

📂 Project Structure

📦 job-scheduler-simulator
 ┣ 📜 scheduler.py         # Main simulation code
 ┣ 📜 algorithms.py        # Contains scheduling algorithms
 ┣ 📜 utils.py             # Helper functions (metrics, Gantt chart)
 ┣ 📜 README.md            # Project documentation
 ┣ 📜 requirements.txt     # Dependencies
 ┗ 📂 examples             # Sample input & output

🧪 Example Input
Processes = [
  { "id": 1, "arrival_time": 0, "burst_time": 5, "priority": 2 },
  { "id": 2, "arrival_time": 1, "burst_time": 3, "priority": 1 },
  { "id": 3, "arrival_time": 2, "burst_time": 8, "priority": 3 }
]

✅ Example Output
Algorithm: FCFS
Average Waiting Time: 3.67
Average Turnaround Time: 8.67
Gantt Chart: P1 -> P2 -> P3

