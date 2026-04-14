using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;// Libreria input-ouput
using System.Reflection;
using System.Windows.Forms;
//Agragamos un espacio de nombre
//Que tiene los metodos de procesamiento de archivo
// Los procedimientos de esta clase se pueden usar en cualquier formulario del proyecto(se colocan AQUI)
//Para que es el split?

namespace pryEDvaldomeroF
{
    internal class clsArchivoTexto
    {
        //Creamos una variable para guardar el nombre del archivo
        public String NombreArchivo = "Colores.txt";

        //Desarrollamos los procedimientos(en el cls prinsipal)
        public void Grabar()
        {
            StreamWriter AD = new StreamWriter(NombreArchivo, true);//Abrir AD para escritura
            AD.WriteLine("Hola !");//Escrive Hola <ENTER>
            AD.Close();//Cerrar AD

        }
        //Sobrecargas del procedimiento grabar
        public void Grabar(String Dato)
        {
            StreamWriter AD = new StreamWriter(NombreArchivo, true);//Abrir AD para escritura
            AD.WriteLine(Dato);//Escrive el contenido de la variable + <ENTER>
            AD.Close();//Cerrar AD
        }
        public void Grabar( String Codigo ,String Nombre)
        {
            StreamWriter AD = new StreamWriter(NombreArchivo, true);//Abrir AD para escritura
            AD.Write(Codigo);//Escrive el contenido de la variable (Sin enter) 
            AD.Write(",");//Escrive punto y coma(sin enter)
            AD.WriteLine(Nombre);//Escrive el contenido de la variable + <ENTER> 
            AD.Close();//Cierra AD
                       // Diferencia entre Write y Writeline
         }

        public void Grabar(String Dato1, String Dato2, String Dato3)
        {
            StreamWriter AD = new StreamWriter(NombreArchivo, true);//Abrir AD para escritura
            AD.Write(Dato1);//Escrive el contenido de la variable (Sin enter) 
            AD.Write(",");//Escrive punto y coma(sin enter)
            AD.Write(Dato2);//Escrive el contenido de la variable (Sin enter) 
            AD.Write(",");//Escrive punto y coma(sin enter)
            AD.WriteLine(Dato3);//Escrive el contenido de la variable + <ENTER> 
            AD.Close();//Cierra AD
                       // Diferencia entre Write y Writeline
        }
        public void Recorrer(ListBox lst)
        {
            String DatoLeido;
            lst.Items.Clear();
            StreamReader AD = new StreamReader(NombreArchivo);
            DatoLeido = AD.ReadLine();
            while(DatoLeido != null)
            {
             lst.Items.Add(DatoLeido);
             DatoLeido = AD.ReadLine(); 
            }
            AD.Close ();


        }

        public void Recorrer(ComboBox lts)
        {
            string DatoLeido;
            lts.Items.Clear();
            StreamReader AD = new StreamReader(NombreArchivo);
            DatoLeido = AD.ReadLine();
            while (DatoLeido != null)
            {
                lts.Items.Add(DatoLeido);
                DatoLeido = AD.ReadLine();
            }
            AD.Close();
            lts.SelectedIndex = 0;
        }


        public void Recorrer(DataGridView Grilla)
        {
            String DatoLeido;
            Grilla.Rows.Clear();
            StreamReader AD = new StreamReader(NombreArchivo);
            DatoLeido = AD.ReadLine();
            while (DatoLeido != null)
            {
                Grilla.Rows.Add(DatoLeido.Split(','));
                DatoLeido = AD.ReadLine();
            }
            AD.Close();
        }

        internal void Grabar(object text)
        {
            throw new NotImplementedException();
        }


    }
}
