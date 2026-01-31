using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace paintFunctions
{
    public partial class Form1 : Form
    {
        private Point Start, End;
        private List<Triangle> trianglesList;
        Bitmap bm;
        Graphics g;
        bool isDrawing = false;
        Point px, py;
        Pen pluma = new Pen(Color.Black, 2);
        Pen borras = new Pen(Color.White, 20);
        Pen pincel = new Pen(Color.Black, 7);

        int x, y, sX, sY, cX, cY;

        ColorDialog cd = new ColorDialog();
        Color New_Color;

        private bool dropperEnabled = false;
        private Color selectedColor;

        private float zoomFactor = 1.0f; // Factor de zoom inicial



        private Font textFont = new Font("Arial", 12);
        private Color textColor = Color.Black;
        private string inputText = "";
        private bool addingText = false;

        private Cursor eraserCursor;
        private Cursor fillCursor;
        private Cursor pincelCursor;
        private Cursor goteroCursor;
        private Cursor zoomCursor;


        public enum TOOL
        {
            SELECT,
            ZOOM,
            GOTERO,
            PEN,
            PINCEL,
            ERASER,
            TEXT,
            FILLCOLOR,
            LINE,
            ELLIPSE,
            RECTANGLE,
            TRIANGLE
        }
        public TOOL curTool = TOOL.SELECT;
        public Form1()
        {
            InitializeComponent();
            lblPunta.Text = " ";
            DoubleBuffered = true;
            g = picLienzo.CreateGraphics();
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            eraserCursor = new Cursor(Properties.Resources.eraserCursor.GetHicon());
            fillCursor = new Cursor(Properties.Resources.rellenoCURSOR.GetHicon());
            pincelCursor = new Cursor(Properties.Resources.pincelCURSOR.GetHicon());
            goteroCursor = new Cursor(Properties.Resources.goteroCURSOR.GetHicon());
            zoomCursor = new Cursor(Properties.Resources.zoomCURSOR.GetHicon());
            pluma.SetLineCap(System.Drawing.Drawing2D.LineCap.Round, System.Drawing.Drawing2D.LineCap.Round, System.Drawing.Drawing2D.DashCap.Round);
            bm = new Bitmap(picLienzo.Width, picLienzo.Height);
            g = Graphics.FromImage(bm);
            g.Clear(Color.White);
            picLienzo.Image = bm;
            trianglesList = new List<Triangle>();
            pluma.Width = (float)pluma_width.Value;
            picLienzo.SizeMode = PictureBoxSizeMode.AutoSize; // Ajustar al tamaño del contenido
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            lblPunta.Text = "";
            btnColor.Visible = false;
            panPuntas.Enabled = false;
            panTexto.Enabled = false;
        }

        private void picBorrar_Click(object sender, EventArgs e)
        {
            curTool = TOOL.ERASER;
            picPincel.Image = Properties.Resources.pincel; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borradorON; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapiz; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.relleno;
            picLinea.Image = Properties.Resources.linea;
            picEllipse.Image = Properties.Resources.circulo;
            picCuadrado.Image = Properties.Resources.cuadrado;
            picPoly.Image = Properties.Resources.poly;
            picCuentagotas.Image = Properties.Resources.gotero;

            picText.Image = Properties.Resources.text;
            this.Cursor = eraserCursor;
            panPuntas.Enabled = true;
            panTexto.Enabled = false;
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            lblPunta.Text = " BORRADOR";
        }

        private void picLienzo_MouseMove(object sender, MouseEventArgs e)
        {
            //int startPointX = lastPoint.X < e.X ? lastPoint.X : e.X;
            //int startPointY = lastPoint.Y < e.Y ? lastPoint.Y : e.Y;

            //int shapeWidth = (lastPoint.X > e.X ? lastPoint.X : e.X) - startPointX;
            //int shapeHeight = (lastPoint.Y > e.Y ? lastPoint.Y : e.Y) - startPointY;

            if (e.Button == MouseButtons.Left)
            {

                if (isDrawing)
                {
                    if (curTool == TOOL.PEN)
                    {
                        px = e.Location;
                        g.DrawLine(pluma, px, py);
                        py = px;

                    }
                    if (curTool == TOOL.ERASER)
                    {
                        px = e.Location;
                        g.DrawLine(borras, px, py);
                        py = px;
                    }
                    if (curTool == TOOL.PINCEL)
                    {
                        px = e.Location;
                        g.DrawLine(pincel, px, py);
                        py = px;

                    }
                }

                if (curTool == TOOL.TRIANGLE)
                {
                    End = e.Location;
                    this.Invalidate();
                }

                //if (curTool == TOOL.TRIANGLE)
                //{
                //    Point point1 = new Point() { X = startPointX, Y = startPointY + shapeHeight };
                //    Point point2 = new Point() { X = startPointX + (shapeWidth / 2), Y = startPointY };
                //    Point point3 = new Point() { X = startPointX + shapeWidth, Y = startPointY + shapeHeight };
                //    g.DrawPolygon(pen, new Point[] { point1, point2, point3 });
                //}
            }
            picLienzo.Refresh();

            x = e.X;
            y = e.Y;
            sX = e.X - cX;
            sY = e.Y - cY;

            if (curTool == TOOL.PEN)
            {
                label1.Text = " Para obtener ayuda, haga clic en los temas de ayuda en el menú de ayuda.";
            }

            if (curTool == TOOL.ELLIPSE)
            {
                label1.Text = " Pos: " + e.X + "," + e.Y;
            }
            if (curTool == TOOL.RECTANGLE)
            {
                label1.Text = " Pos: " + e.X + "," + e.Y;
            }
            if (curTool == TOOL.LINE)
            {
                label1.Text = " Pos: " + e.X + "," + e.Y;
            }

        }

        private void picLienzo_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            Start = End = e.Location;
            //lastPoint = e.Location;
            py = e.Location;

            cX = e.X;
            cY = e.Y;

        }

        private void picLienzo_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawing = false;

            sX = x - cX;
            sY = y - cY;

            if (curTool == TOOL.ELLIPSE)
            {
                g.DrawEllipse(pluma, cX, cY, sX, sY);
            }
            if (curTool == TOOL.RECTANGLE)
            {
                g.DrawRectangle(pluma, cX, cY, sX, sY);
            }
            if (curTool == TOOL.LINE)
            {
                g.DrawLine(pluma, cX, cY, x, y);
            }
            if (curTool == TOOL.TRIANGLE)
            {
                //Triangle triangle = new Triangle(Start, End);
                //trianglesList.Add(triangle);
                //Invalidate();
                End = e.Location;
                this.Invalidate();
                Point point1 = Start;
                Point point2 = new Point((Start.X + End.X) / 2, End.Y);
                Point point3 = End;
                g.DrawPolygon(pluma, new Point[] { point1, point2, point3 });
            }

        }

        private void picLienzo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (isDrawing)
            {
                if (curTool == TOOL.ELLIPSE)
                {
                    g.DrawEllipse(pluma, cX, cY, sX, sY);

                }
                if (curTool == TOOL.RECTANGLE)
                {
                    g.DrawRectangle(pluma, cX, cY, sX, sY);
                }
                if (curTool == TOOL.LINE)
                {
                    g.DrawLine(pluma, cX, cY, x, y);
                }
                if (curTool == TOOL.TRIANGLE)
                {
                    //End = PointToClient(MousePosition);
                    //Triangle triangle = new Triangle(Start, End);
                    //triangle.Draw(g, pen);
                    Point point1 = Start;
                    Point point2 = new Point((Start.X + End.X) / 2, End.Y);
                    Point point3 = End;
                    g.DrawPolygon(pluma, new Point[] { point1, point2, point3 });
                }
            }
            //foreach (var triangle in trianglesList)
            //{
            //    triangle.Draw(g, pen);
            //}
        }

        private void btnDarkGreen_Click(object sender, EventArgs e)
        {
            New_Color = Color.DarkGreen;

            picLienzo.BackColor = New_Color;
            pluma.Color = Color.DarkGreen;
            pincel.Color = Color.DarkGreen;
            btnColor1.BackColor = Color.DarkGreen;
        }

        private void coloresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cd.ShowDialog();
            New_Color = cd.Color;
            picLienzo.BackColor = cd.Color;
            pluma.Color = cd.Color;
            btnColor1.BackColor = cd.Color;
        }

        private void picCurva_Click(object sender, EventArgs e)
        {

        }

        private void picLinea_Click(object sender, EventArgs e)
        {
            curTool = TOOL.LINE;
            picPincel.Image = Properties.Resources.pincel; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borrador; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapiz; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.relleno;
            picLinea.Image = Properties.Resources.lineaON;
            picEllipse.Image = Properties.Resources.circulo;
            picCuadrado.Image = Properties.Resources.cuadrado;
            picPoly.Image = Properties.Resources.poly;
            picCuentagotas.Image = Properties.Resources.gotero;

            picText.Image = Properties.Resources.text;
            this.Cursor = Cursors.Cross;
            panPuntas.Enabled = true;
            panTexto.Enabled = false;
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            lblPunta.Text = "     LINEA";
        }

        private void picPencil_Click(object sender, EventArgs e)
        {

            curTool = TOOL.PEN;
            panPuntas.Enabled = true;
            panTexto.Enabled = false;
            picPincel.Image = Properties.Resources.pincel; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borrador; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapizONpng; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.relleno;
            picLinea.Image = Properties.Resources.linea;
            picEllipse.Image = Properties.Resources.circulo;
            picCuadrado.Image = Properties.Resources.cuadrado;
            picPoly.Image = Properties.Resources.poly;
            picCuentagotas.Image = Properties.Resources.gotero;

            picText.Image = Properties.Resources.text;
            lblPunta.Text = "    LAPIZ";
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            this.Cursor = Cursors.Cross;
        }

        private void picText_Click(object sender, EventArgs e)
        {
            curTool = TOOL.TEXT;
            picPincel.Image = Properties.Resources.pincel; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borrador; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapiz; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.relleno;
            picLinea.Image = Properties.Resources.linea;
            picEllipse.Image = Properties.Resources.circulo;
            picCuadrado.Image = Properties.Resources.cuadrado;
            picPoly.Image = Properties.Resources.poly;
            picCuentagotas.Image = Properties.Resources.gotero;

            picText.Image = Properties.Resources.textON;
            this.Cursor = Cursors.IBeam;
            panPuntas.Enabled = false;
            panTexto.Enabled = true;
            lblPunta.Text = "";
            btnFuente.Visible = true;
            btnTamaño.Visible = true;
            btnColor.Visible = true;
        }

        private void picFill_Click(object sender, EventArgs e)
        {
            curTool = TOOL.FILLCOLOR;
            picPincel.Image = Properties.Resources.pincel; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borrador; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapiz; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.rellenoON;
            picLinea.Image = Properties.Resources.linea;
            picEllipse.Image = Properties.Resources.circulo;
            picCuadrado.Image = Properties.Resources.cuadrado;
            picPoly.Image = Properties.Resources.poly;
            picCuentagotas.Image = Properties.Resources.gotero;

            picText.Image = Properties.Resources.text;
            this.Cursor = fillCursor;
            panPuntas.Enabled = false;
            panTexto.Enabled = false;
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            lblPunta.Text = "";
        }

        private void picCuadrado_Click(object sender, EventArgs e)
        {
            curTool = TOOL.RECTANGLE;
            picPincel.Image = Properties.Resources.pincel; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borrador; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapiz; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.relleno;
            picLinea.Image = Properties.Resources.linea;
            picEllipse.Image = Properties.Resources.circulo;
            picCuadrado.Image = Properties.Resources.cuadradoON;
            picPoly.Image = Properties.Resources.poly;
            picCuentagotas.Image = Properties.Resources.gotero;

            picText.Image = Properties.Resources.text;
            this.Cursor = Cursors.Cross;
            panPuntas.Enabled = true;
            panTexto.Enabled = false;
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            lblPunta.Text = "RECTÁNGULO";
        }

        private void picEllipse_Click(object sender, EventArgs e)
        {
            curTool = TOOL.ELLIPSE;
            picPincel.Image = Properties.Resources.pincel; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borrador; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapiz; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.relleno;
            picLinea.Image = Properties.Resources.linea;
            picEllipse.Image = Properties.Resources.circuloON;
            picCuadrado.Image = Properties.Resources.cuadrado;
            picPoly.Image = Properties.Resources.poly;
            picCuentagotas.Image = Properties.Resources.gotero;

            picText.Image = Properties.Resources.text;
            this.Cursor = Cursors.Cross;
            panPuntas.Enabled = true;
            panTexto.Enabled = false;
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            lblPunta.Text = "   CIRCULO";
        }

        private void picPoly_Click(object sender, EventArgs e)
        {
            curTool = TOOL.TRIANGLE;
            //toolStripStatusLabel1.Text = "Triangle is not working properly";
            picPincel.Image = Properties.Resources.pincel; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borrador; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapiz; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.relleno;
            picLinea.Image = Properties.Resources.linea;
            picEllipse.Image = Properties.Resources.circulo;
            picCuadrado.Image = Properties.Resources.cuadrado;
            picPoly.Image = Properties.Resources.polyON;
            picCuentagotas.Image = Properties.Resources.gotero;

            picText.Image = Properties.Resources.text;
            this.Cursor = Cursors.Cross;
            panPuntas.Enabled = true;
            panTexto.Enabled = false;
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            lblPunta.Text = " TRIÁNGULO";
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string message = "¿Quieres guardar el dibujo?";
            string title = "Cerrar Ventana";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, title, buttons, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                guardarComoToolStripMenuItem.PerformClick();
            }
            else
            {
                g.Clear(Color.White);
                picLienzo.Image = bm;
                curTool = TOOL.SELECT;
            }
        }

        private void picRefresh_Click(object sender, EventArgs e)
        {
            g.Clear(Color.White);
            picLienzo.Refresh();
            curTool = TOOL.SELECT;
            trianglesList.Clear();
            lblPunta.Text = "";
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            panPuntas.Enabled = false;
        }

        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (picLienzo.Image != null)
                {
                    var sdf = new SaveFileDialog();
                    sdf.Filter = "Archivos de imagen|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
                    sdf.Title = "Guardar imagen";

                    if (sdf.ShowDialog() == DialogResult.OK)
                    {
                        Bitmap btm = bm.Clone(new Rectangle(0, 0, picLienzo.Width, picLienzo.Height), bm.PixelFormat);
                        btm.Save(sdf.FileName, ImageFormat.Jpeg);
                        MessageBox.Show("La imagen se guardó correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else if (picLienzo.Image == null)
                    {
                        MessageBox.Show("Dibuja algo primero.", "Lienzo en blanco", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }
                }
            }
            catch
            {
                MessageBox.Show("SIN MEMORIA", "ERROR 464", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }


        private void picLienzo_MouseClick(object sender, MouseEventArgs e)
        {
            if (curTool == TOOL.FILLCOLOR)
            {
                Point point = set_Point(picLienzo, e.Location);
                Fill(bm, point.X, point.Y, New_Color);
            }
            if (curTool == TOOL.GOTERO)
            {
                // Obtener el color del píxel en la posición del mouse
                New_Color = bm.GetPixel(e.X, e.Y);
                picLienzo.BackColor = New_Color;
                pluma.Color = New_Color;
                // Actualizar el color seleccionado en algún lugar de la interfaz de usuario (por ejemplo, en un cuadro de color)
                btnColor1.BackColor = New_Color;

                // Desactivar el modo de "gotero" después de seleccionar el color
                dropperEnabled = false;
            }
            if (curTool == TOOL.TEXT)
            {
                // Mostrar un cuadro de diálogo de entrada de texto
                inputText = Microsoft.VisualBasic.Interaction.InputBox("Ingrese el texto:", "Agregar Texto", "");

                if (!string.IsNullOrWhiteSpace(inputText))
                {
                    // Dibujar el texto en el lienzo
                    using (Font font = new Font(textFont.FontFamily, textFont.Size, textFont.Style))
                    {
                        using (SolidBrush brush = new SolidBrush(textColor))
                        {
                            g.DrawString(inputText, font, brush, e.Location);
                        }
                    }
                    picLienzo.Invalidate(); // Actualizar el PictureBox
                }
            }
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.tif;...";
            ofd.Title = "Abrir imagen";


            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picLienzo.ImageLocation = ofd.FileName;
            }
        }
        static Point set_Point(PictureBox pb, Point pt)
        {
            float px = 1f * pb.Width / pb.Width;
            float py = 1f * pb.Height / pb.Height;
            return new Point((int)(pt.X * px), (int)(pt.Y * py));
        }

        private void Validate(Bitmap bm, Stack<Point> sp, int x, int y, Color Old_Color, Color New_Color)
        {
            Color cx = bm.GetPixel(x, y);
            if (cx == Old_Color)
            {
                sp.Push(new Point(x, y));
                bm.SetPixel(x, y, New_Color);
            }
        }

        public void Fill(Bitmap bm, int x, int y, Color New_Clr)
        {
            Color Old_Color = bm.GetPixel(x, y);
            Stack<Point> pixel = new Stack<Point>();
            pixel.Push(new Point(x, y));
            bm.SetPixel(x, y, New_Clr);
            if (Old_Color == New_Clr) { return; }

            while (pixel.Count > 0)
            {
                Point pt = (Point)pixel.Pop();
                if (pt.X > 0 && pt.Y > 0 && pt.X < bm.Width - 1 && pt.Y < bm.Height - 1)
                {
                    Validate(bm, pixel, pt.X - 1, pt.Y, Old_Color, New_Clr);
                    Validate(bm, pixel, pt.X, pt.Y - 1, Old_Color, New_Clr);
                    Validate(bm, pixel, pt.X + 1, pt.Y, Old_Color, New_Clr);
                    Validate(bm, pixel, pt.X, pt.Y + 1, Old_Color, New_Clr);
                }
            }
        }



        private void picPencil_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void picPencil_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void picPincel_Click(object sender, EventArgs e)
        {
            curTool = TOOL.PINCEL;
            picPincel.Image = Properties.Resources.pincelON; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borrador; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapiz; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.relleno;
            picLinea.Image = Properties.Resources.linea;
            picEllipse.Image = Properties.Resources.circulo;
            picCuadrado.Image = Properties.Resources.cuadrado;
            picPoly.Image = Properties.Resources.poly;
            picCuentagotas.Image = Properties.Resources.gotero;

            picText.Image = Properties.Resources.text;
            this.Cursor = pincelCursor;
            panPuntas.Enabled = true;
            panTexto.Enabled = false;
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            lblPunta.Text = "    PINCEL";
        }

        private void picPincel_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void picFill_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void pluma_width_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void pluma_width_ValueChanged(object sender, EventArgs e)
        {
            pluma.Width = (float)pluma_width.Value;
            borras.Width = (float)pluma_width.Value;
            pincel.Width = (int)pluma_width.Value + 7;
        }

        //colores
        #region
        private void btnBlack_Click(object sender, EventArgs e)
        {
            New_Color = Color.Black;

            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Black;
            pincel.Color = Color.Black;
            btnColor1.BackColor = Color.Black;
        }

        private void btnWhite_Click(object sender, EventArgs e)
        {
            New_Color = Color.White;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.White;
            pincel.Color = Color.White;
            btnColor1.BackColor = Color.White;
        }

        private void btnDimGray_Click(object sender, EventArgs e)
        {
            New_Color = Color.DimGray;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.DimGray;
            pincel.Color = Color.DimGray;
            btnColor1.BackColor = Color.DimGray;
        }

        private void btnSilver_Click(object sender, EventArgs e)
        {
            New_Color = Color.Silver;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Silver;
            pincel.Color = Color.Silver;
            btnColor1.BackColor = Color.Silver;
        }

        private void btnDarkRed_Click(object sender, EventArgs e)
        {
            New_Color = Color.DarkRed;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.DarkRed;
            pincel.Color = Color.DarkRed;
            btnColor1.BackColor = Color.DarkRed;
        }

        private void btnRed_Click(object sender, EventArgs e)
        {
            New_Color = Color.Red;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Red;
            pincel.Color = Color.Red;
            btnColor1.BackColor = Color.Red;
        }

        private void btnOlive_Click(object sender, EventArgs e)
        {
            New_Color = Color.Olive;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Olive;
            pincel.Color = Color.Olive;
            btnColor1.BackColor = Color.Olive;
        }

        private void btnYellow_Click(object sender, EventArgs e)
        {
            New_Color = Color.Yellow;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Yellow;
            pincel.Color = Color.Yellow;
            btnColor1.BackColor = Color.Yellow;
        }

        private void btnLime_Click(object sender, EventArgs e)
        {
            New_Color = Color.Lime;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Lime;
            pincel.Color = Color.Lime;
            btnColor1.BackColor = Color.Lime;
        }

        private void btnDarkCyan_Click(object sender, EventArgs e)
        {
            New_Color = Color.DarkCyan;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.DarkCyan;
            pincel.Color = Color.DarkCyan;
            btnColor1.BackColor = Color.DarkCyan;
        }

        private void btnAqua_Click(object sender, EventArgs e)
        {
            New_Color = Color.Aqua;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Aqua;
            pincel.Color = Color.Aqua;
            btnColor1.BackColor = Color.Aqua;
        }

        private void btnNavy_Click(object sender, EventArgs e)
        {
            New_Color = Color.Navy;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Navy;
            pincel.Color = Color.Navy;
            btnColor1.BackColor = Color.Navy;
        }

        private void btnBlue_Click(object sender, EventArgs e)
        {
            New_Color = Color.Blue;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Blue;
            pincel.Color = Color.Blue;
            btnColor1.BackColor = Color.Blue;
        }

        private void btnIndigo_Click(object sender, EventArgs e)
        {
            New_Color = Color.Indigo;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Indigo;
            pincel.Color = Color.Indigo;
            btnColor1.BackColor = Color.Indigo;
        }

        private void btnFuchsia_Click(object sender, EventArgs e)
        {
            New_Color = Color.Fuchsia;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Fuchsia;
            pincel.Color = Color.Fuchsia;
            btnColor1.BackColor = Color.Fuchsia;
        }

        private void btnBrown_Click(object sender, EventArgs e)
        {
            New_Color = Color.Brown;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Brown;
            pincel.Color = Color.Brown;
            btnColor1.BackColor = Color.Brown;
        }

        private void btnBisque_Click(object sender, EventArgs e)
        {
            New_Color = Color.Bisque;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Bisque;
            pincel.Color = Color.Bisque;
            btnColor1.BackColor = Color.Bisque;
        }

        private void btnPeachPuff_Click(object sender, EventArgs e)
        {
            New_Color = Color.PeachPuff;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.PeachPuff;
            pincel.Color = Color.PeachPuff;
            btnColor1.BackColor = Color.PeachPuff;
        }

        private void btnLightCoral_Click(object sender, EventArgs e)
        {
            New_Color = Color.LightCoral;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.LightCoral;
            pincel.Color = Color.LightCoral;
            btnColor1.BackColor = Color.LightCoral;
        }

        private void btnChocolate_Click(object sender, EventArgs e)
        {
            New_Color = Color.Chocolate;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Chocolate;
            pincel.Color = Color.Chocolate;
            btnColor1.BackColor = Color.Chocolate;
        }

        private void btnGold_Click(object sender, EventArgs e)
        {
            New_Color = Color.Gold;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Gold;
            pincel.Color = Color.Gold;
            btnColor1.BackColor = Color.Gold;
        }

        private void btnGreen_Click(object sender, EventArgs e)
        {
            New_Color = Color.Green;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Green;
            pincel.Color = Color.Green;
            btnColor1.BackColor = Color.Green;
        }

        private void btnSkyBlue_Click(object sender, EventArgs e)
        {
            New_Color = Color.SkyBlue;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.SkyBlue;
            pincel.Color = Color.SkyBlue;
            btnColor1.BackColor = Color.SkyBlue;
        }

        private void btnOrange_Click(object sender, EventArgs e)
        {
            New_Color = Color.Orange;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Orange;
            pincel.Color = Color.Orange;
            btnColor1.BackColor = Color.Orange;
        }

        private void btnPurple_Click(object sender, EventArgs e)
        {
            New_Color = Color.Purple;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Purple;
            pincel.Color = Color.Purple;
            btnColor1.BackColor = Color.Purple;
        }

        private void btnTurquoise_Click(object sender, EventArgs e)
        {
            New_Color = Color.Turquoise;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.Turquoise;
            pincel.Color = Color.Turquoise;
            btnColor1.BackColor = Color.Turquoise;
        }

        private void btnHotPink_Click(object sender, EventArgs e)
        {
            New_Color = Color.HotPink;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.HotPink;
            pincel.Color = Color.HotPink;
            btnColor1.BackColor = Color.HotPink;
        }

        private void btnSaddleBrown_Click(object sender, EventArgs e)
        {
            New_Color = Color.SaddleBrown;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.SaddleBrown;
            pincel.Color = Color.SaddleBrown;
            btnColor1.BackColor = Color.SaddleBrown;
        }

        private void btnDarkKhaki_Click(object sender, EventArgs e)
        {
            New_Color = Color.DarkKhaki;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.DarkKhaki;
            pincel.Color = Color.DarkKhaki;
            btnColor1.BackColor = Color.DarkKhaki;
        }

        private void btnPaleGreen_Click(object sender, EventArgs e)
        {
            New_Color = Color.PaleGreen;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.PaleGreen;
            pincel.Color = Color.PaleGreen;
            btnColor1.BackColor = Color.PaleGreen;
        }

        private void btnMediumSeaGreen_Click(object sender, EventArgs e)
        {
            New_Color = Color.MediumSeaGreen;
            picLienzo.BackColor = New_Color;
            pluma.Color = Color.MediumSeaGreen;
            pincel.Color = Color.MediumSeaGreen;
            btnColor1.BackColor = Color.MediumSeaGreen;
        }
        #endregion

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (picLienzo.Image != null)
            {
                var sdf = new SaveFileDialog();
                sdf.Filter = "Archivos de imagen|*.bmp;*.jpg;*.jpeg;*.png;";
                sdf.Title = "Guardar imagen";

                if (sdf.ShowDialog() == DialogResult.OK)
                {
                    Bitmap btm = bm.Clone(new Rectangle(0, 0, picLienzo.Width, picLienzo.Height), bm.PixelFormat);
                    btm.Save(sdf.FileName, ImageFormat.Png);
                    MessageBox.Show("La imagen se guardó correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else if (picLienzo.Image == null)
                {
                    MessageBox.Show("Dibuja algo primero.", "Lienzo en blanco", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
        }

        private void importarAlLienzoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.tif;...";
            ofd.Title = "Abrir imagen";


            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picLienzo.ImageLocation = ofd.FileName;
            }
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("¡Hola! Gracias por usar Mr.L Paint. Si eres nuevo en este programa, aquí tienes una guía rápida para ayudarte a empezar:\r\n\r\nHerramientas de Dibujo: En la parte izquierda o superior de la ventana, encontrarás las herramientas de dibujo básicas, como lápiz, pincel, borrador, etc. Haz clic en una herramienta para seleccionarla y usarla en tu lienzo de dibujo.\r\n\r\nColores: Justo al lado de las herramientas de dibujo, verás una paleta de colores. Haz clic en un color para seleccionarlo y empezar a dibujar con ese color.\r\n\r\nTamaño de Pincel/Borrador: Algunas herramientas, como el pincel o el borrador, pueden tener ajustes de tamaño. Puedes cambiar el tamaño del pincel o borrador seleccionando un valor de tamaño en la barra de herramientas o utilizando los controles deslizantes.\r\n\r\nLienzo de Dibujo: En el centro de la ventana, verás un área blanca o de color claro que es tu lienzo de dibujo. Aquí es donde puedes dibujar libremente utilizando las herramientas y colores disponibles.\r\n\r\nGuardar y Cargar: Para guardar tu obra de arte, haz clic en \"Archivo\" en la barra de menú y selecciona \"Guardar\" o \"Guardar como...\". Para cargar una imagen guardada previamente, haz clic en \"Archivo\" y selecciona \"Abrir\".\r\n\r\nAyuda Adicional: Si necesitas más ayuda o información sobre una herramienta o función específica, puedes consultar la sección de Ayuda en el menú o buscar en la documentación del programa.\r\n\r\n¡Esperamos que disfrutes dibujando con nuestro programa! Si tienes alguna pregunta o problema, no dudes en contactar con nuestro equipo de soporte técnico.\r\n\r\n¡Diviértete dibujando!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Crear un nuevo bitmap para dibujar
            bm = new Bitmap(picLienzo.Width, picLienzo.Height);
            g = Graphics.FromImage(bm);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Limpiar el bitmap con un fondo blanco
            g.Clear(Color.White);

            // Mostrar el bitmap en el PictureBox
            picLienzo.Image = bm;


        }

        private void picCuentagotas_Click(object sender, EventArgs e)
        {
            curTool = TOOL.GOTERO;
            picPincel.Image = Properties.Resources.pincel; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borrador; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapiz; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.relleno;
            picLinea.Image = Properties.Resources.linea;
            picEllipse.Image = Properties.Resources.circulo;
            picCuadrado.Image = Properties.Resources.cuadrado;
            picPoly.Image = Properties.Resources.poly;
            picCuentagotas.Image = Properties.Resources.goteroON;

            picText.Image = Properties.Resources.text;
            this.Cursor = goteroCursor;
            panPuntas.Enabled = false;
            panTexto.Enabled = false;
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            lblPunta.Text = "";
        }

        private void picZoom_Click(object sender, EventArgs e)
        {
            curTool = TOOL.ZOOM;
            picPincel.Image = Properties.Resources.pincel; // Cambiar a la segunda imagen
            picBorrar.Image = Properties.Resources.borrador; // Cambiar a la primera imagen
            picPencil.Image = Properties.Resources.lapiz; // Cambiar a la segunda imagen
            picFill.Image = Properties.Resources.relleno;
            picLinea.Image = Properties.Resources.linea;
            picEllipse.Image = Properties.Resources.circulo;
            picCuadrado.Image = Properties.Resources.cuadrado;
            picPoly.Image = Properties.Resources.poly;
            picCuentagotas.Image = Properties.Resources.gotero;

            picText.Image = Properties.Resources.text;
            this.Cursor = zoomCursor;
            panPuntas.Enabled = false;
            panTexto.Enabled = false;
            btnFuente.Visible = false;
            btnTamaño.Visible = false;
            btnColor.Visible = false;
            lblPunta.Text = "";
        }


        private void picLienzo_Click(object sender, EventArgs e)
        {
            if (curTool == TOOL.ZOOM)
            {
                MouseEventArgs mouseArgs = e as MouseEventArgs;
                if (mouseArgs.Button == MouseButtons.Left)
                {
                    // Incrementar el factor de zoom al hacer clic izquierdo
                    zoomFactor *= 2.0f;
                    label1.Text = ("Acercar");
                }
                else if (mouseArgs.Button == MouseButtons.Right)
                {
                    // Reducir el factor de zoom al hacer clic derecho
                    zoomFactor /= 2.0f;
                    label1.Text = ("Alejar");
                }

                // Aplicar el factor de zoom a la imagen en el PictureBox
                picLienzo.Image = ZoomImage(bm, zoomFactor);
            }
        }
        private Bitmap ZoomImage(Image image, float zoomFactor)
        {
            int newWidth = (int)(image.Width * zoomFactor);
            int newHeight = (int)(image.Height * zoomFactor);
            Bitmap zoomedBitmap = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(zoomedBitmap))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(image, new Rectangle(0, 0, newWidth, newHeight));
            }
            return zoomedBitmap;
        }

        private void btnFuente_Click(object sender, EventArgs e)
        {
            // Mostrar el diálogo de selección de fuente
            FontDialog fontDialog = new FontDialog();
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                textFont = fontDialog.Font;
            }
        }

        private void btnTamaño_Click(object sender, EventArgs e)
        {
            // Mostrar el cuadro de diálogo para ingresar el tamaño de fuente
            string sizeInput = Microsoft.VisualBasic.Interaction.InputBox("Ingrese el tamaño de la fuente:", "Tamaño de Fuente", textFont.Size.ToString());
            float size;
            if (float.TryParse(sizeInput, out size))
            {
                textFont = new Font(textFont.FontFamily, size, textFont.Style);
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            // Mostrar el diálogo de selección de color
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                textColor = colorDialog.Color;
            }
        }

        private void btnDarkGreen_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void panel2_MouseEnter(object sender, EventArgs e)
        {
            panel2.Cursor = Cursors.Default;
        }

        private void panel1_MouseEnter(object sender, EventArgs e)
        {
            panel1.Cursor = Cursors.Hand;
        }

        private void picSelectSquare_Click(object sender, EventArgs e)
        {

        }

    }
}