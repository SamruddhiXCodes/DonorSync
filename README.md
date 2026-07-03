# 🎬 AI Netflix Data Analyzer

A premium AI-powered analytics dashboard for Netflix dataset exploration, built with Streamlit and Claude AI.

---

## ✨ Features

| Feature | Description |
|---|---|
| 📤 **File Upload** | Drag-and-drop CSV upload with instant parsing |
| 📊 **Dashboard** | 7+ interactive Plotly charts with dark Netflix theme |
| 🤖 **AI Insights** | Claude-generated strategic business observations |
| 💬 **AI Assistant** | Multi-turn chat to ask anything about your data |
| 🔍 **Filter & Explore** | Dynamic filters + downloadable filtered results |
| 📋 **Dataset Preview** | Column overview, missing values, first 10 rows |

---

## 🚀 Quick Start

### 1. Clone / Download

```bash
# Create project folder
mkdir netflix-analyzer && cd netflix-analyzer
# Copy app.py and requirements.txt here
```

### 2. Install Dependencies

```bash
pip install -r requirements.txt
```

### 3. Set Your Anthropic API Key

```bash
# Option A — Environment variable (recommended)
export ANTHROPIC_API_KEY="sk-ant-..."

# Option B — Streamlit secrets
# Create .streamlit/secrets.toml:
# ANTHROPIC_API_KEY = "sk-ant-..."
```

### 4. Get the Dataset

Download the **Netflix Movies and TV Shows** dataset from Kaggle:  
👉 https://www.kaggle.com/datasets/shivamb/netflix-shows

Save it as `netflix_titles.csv` in your project folder (or upload directly in the app).

### 5. Run the App

```bash
streamlit run app.py
```

Open your browser at **http://localhost:8501**

---

## 📁 Project Structure

```
netflix-analyzer/
├── app.py              # Main application (all-in-one)
├── requirements.txt    # Python dependencies
└── README.md           # This file
```

---

## 🎨 Tech Stack

- **Frontend**: Streamlit + Custom CSS (Netflix dark theme)
- **Charts**: Plotly (interactive, dark-themed)
- **AI**: Anthropic Claude Sonnet 4
- **Data**: Pandas + NumPy
- **Fonts**: Bebas Neue + Outfit (Google Fonts)

---

## 💡 Expected Dataset Columns

The app auto-detects columns (case-insensitive). Works best with:

| Column | Description |
|---|---|
| `type` | Movie or TV Show |
| `title` | Content title |
| `director` | Director name(s) |
| `country` | Production country |
| `release_year` | Year of release |
| `rating` | Content rating (PG, R, etc.) |
| `duration` | Runtime (e.g. "90 min") |
| `listed_in` | Genre(s) |

---

## 🔧 Troubleshooting

**Charts not showing?**  
→ Ensure your CSV has the expected columns (see above)

**AI features not working?**  
→ Check your `ANTHROPIC_API_KEY` is set correctly

**Slow loading?**  
→ Large datasets (>100k rows) may take a few seconds — this is normal

---

## 📸 App Pages

1. **Upload Dataset** — Hero landing + file uploader
2. **Dashboard** — KPI cards + 7 interactive charts + filter explorer
3. **AI Insights** — Claude-generated business observations
4. **AI Assistant** — Multi-turn data Q&A chatbot

---

*Built with ❤️ using Streamlit + Claude AI*
