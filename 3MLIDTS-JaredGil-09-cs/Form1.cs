using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;

namespace _3MLIDTS_JaredGil_09_cs
{
    public partial class Form1 : Form
    {
       
            delegate void SetTextDelegate(string value);
            public SerialPort ArduinoPort { get; }

            public Form1()
            {
                InitializeComponent();

                ArduinoPort = new SerialPort();
                ArduinoPort.PortName = "COM3"; // Determinado directamente por cada equipo
                ArduinoPort.BaudRate = 9600;
                ArduinoPort.DataBits = 8;
                ArduinoPort.ReadTimeout = 500;
                ArduinoPort.WriteTimeout = 500;
                ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);

                btnConectar.Click += btnConectar_Click;
            }

            private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
            {
                string dato = ArduinoPort.ReadLine();
                EscribirTxt(dato);
            }

            private void EscribirTxt(string dato)
            {
                if (InvokeRequired)
                {
                    try
                    {
                        Invoke(new SetTextDelegate(EscribirTxt), dato);
                    }
                    catch
                    {
                        Console.WriteLine("Error");
                    }
                }
                else
                {
                    lb3.Text = dato;
                }
            }

            private void btnConectar_Click(object sender, EventArgs e)
            {
                btnDesconectar.Enabled = true;
                try
                {
                    if (!ArduinoPort.IsOpen)
                    {
                        ArduinoPort.Open();
                    }

                    if (int.TryParse(tbLimiteTemp.Text, out int temperaturaLimit))
                    {
                        string LimiteString = temperaturaLimit.ToString();
                        ArduinoPort.Write(LimiteString);
                    }
                    else
                    {
                        MessageBox.Show("Ingrese los valores numéricos en el límite de temperatura",
                            "Error del Valor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    lbConexion.Text = "Conexión OK";
                    lbConexion.ForeColor = Color.Lime;
                }
                catch
                {
                    MessageBox.Show("Configure el puerto de comunicación correcto o desconecte",
                        "Error de Puerto de Comunicación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

         

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDesconectar_Click_1(object sender, EventArgs e)
        {
            btnConectar.Enabled = true;
            btnDesconectar.Enabled = false;

            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.Close();
            }

            lbConexion.Text = "Desconectado";
            lbConexion.ForeColor = Color.Red;
            lb3.Text = "00.00";

        }

        private void lb3_Click(object sender, EventArgs e)
        {

        }

        private void lbConexion_Click(object sender, EventArgs e)
        {

        }

        private void tbLimiteTemp_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }





