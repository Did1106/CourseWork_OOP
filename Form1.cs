using System;
using System.Drawing;
using System.Windows.Forms;

namespace CourseWork_OOP
{
    public partial class Form1 : Form
    {
        public enum CellState { Healthy, Infected, Immune }

        public class Cell
        {
            public CellState State { get; set; }
            public int Timer { get; set; }
        }

        private int gridSize = 51;
        // Додано null!, щоб прибрати жовте попередження CS8618
        private Cell[,] grid = null!;
        private int currentTick = 0;
        private Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            InitializeGrid();
        }

        private void InitializeGrid()
        {
            if (gridSize % 2 == 0) gridSize++;
            numGridSize.Value = gridSize;

            grid = new Cell[gridSize, gridSize];
            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    grid[x, y] = new Cell { State = CellState.Healthy, Timer = 0 };
                }
            }

            // Стартова точка інфекції в центрі
            grid[gridSize / 2, gridSize / 2].State = CellState.Infected;
            grid[gridSize / 2, gridSize / 2].Timer = 1;

            currentTick = 0;
            lblTick.Text = $"Час (Крок): {currentTick}";
            pictureBoxGrid.Invalidate();
        }

        private void NextTick()
        {
            Cell[,] nextGrid = new Cell[gridSize, gridSize];

            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    Cell currentCell = grid[x, y];
                    Cell nextCell = new Cell { State = currentCell.State, Timer = currentCell.Timer };

                    if (currentCell.State == CellState.Healthy)
                    {
                        int infectedNeighbors = CountInfectedNeighbors(x, y);
                        for (int i = 0; i < infectedNeighbors; i++)
                        {
                            // Шанс передачі хвороби 50 відсотків
                            if (rnd.NextDouble() < 0.5)
                            {
                                nextCell.State = CellState.Infected;
                                nextCell.Timer = 1;
                                break;
                            }
                        }
                    }
                    else if (currentCell.State == CellState.Infected)
                    {
                        // Перехід у стан імунітету після шести кроків
                        if (currentCell.Timer < 6)
                        {
                            nextCell.Timer++;
                        }
                        else
                        {
                            nextCell.State = CellState.Immune;
                            nextCell.Timer = 1;
                        }
                    }
                    else if (currentCell.State == CellState.Immune)
                    {
                        // Завершення дії імунітету після чотирьох кроків
                        if (currentCell.Timer < 4)
                        {
                            nextCell.Timer++;
                        }
                        else
                        {
                            nextCell.State = CellState.Healthy;
                            nextCell.Timer = 0;
                        }
                    }

                    nextGrid[x, y] = nextCell;
                }
            }

            grid = nextGrid;
            currentTick++;
            lblTick.Text = $"Час (Крок): {currentTick}";
            pictureBoxGrid.Invalidate();
        }

        private int CountInfectedNeighbors(int x, int y)
        {
            int count = 0;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;

                    int nx = x + dx;
                    int ny = y + dy;

                    if (nx >= 0 && nx < gridSize && ny >= 0 && ny < gridSize)
                    {
                        if (grid[nx, ny].State == CellState.Infected)
                        {
                            count++;
                        }
                    }
                }
            }
            return count;
        }

        private void pictureBoxGrid_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int cellWidth = pictureBoxGrid.Width / gridSize;
            int cellHeight = pictureBoxGrid.Height / gridSize;

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Brush brushHealthy = new SolidBrush(Color.FromArgb(240, 255, 240));
            Brush brushInfected = Brushes.Crimson;
            Brush brushImmune = Brushes.SlateGray;
            Pen gridPen = new Pen(Color.LightGray, 1);

            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    Rectangle rect = new Rectangle(x * cellWidth, y * cellHeight, cellWidth, cellHeight);

                    Brush currentBrush = brushHealthy;
                    if (grid[x, y].State == CellState.Infected) currentBrush = brushInfected;
                    else if (grid[x, y].State == CellState.Immune) currentBrush = brushImmune;

                    g.FillRectangle(currentBrush, rect);
                    g.DrawRectangle(gridPen, rect);
                }
            }
        }

        private void btnStartPause_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                timer1.Stop();
                btnStartPause.Text = "Старт";
            }
            else
            {
                timer1.Start();
                btnStartPause.Text = "Пауза";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            btnStartPause.Text = "Старт";
            InitializeGrid();
        }

        private void numGridSize_ValueChanged(object sender, EventArgs e)
        {
            gridSize = (int)numGridSize.Value;
            InitializeGrid();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            NextTick();
        }
    }
}