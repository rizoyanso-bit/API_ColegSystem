using System.Net.Mail;

namespace API_ColegSystem.Clases_logica
{
    public class Comprobar
    {
        public static int IdModulo = 1;

        //Comprueba si un objeto tiene todas sus propiedades nulas, si es asi devuelde un array vacio,
        //si no es asi devuelve un array con los nombres de las propiedades que no son nulas

        //objActualizar es el objeto que se va a actualizar es decir tiene todas las propiedades del registro
        //obj es el objeto que va cambiar, la informacion que se va a actualizar (objActualizar)
        public static object? InyectarObjeto(object obj, object objActualizar)
        {
            var propiedades = obj.GetType().GetProperties();
            if(propiedades== null) { return null; }
            var propiedadesNoVacias = propiedades.Where(p => p.GetValue(obj) != null).Select(p => p.Name).ToArray();

            if (propiedadesNoVacias.Length == 0 )
            {
                return null;
            }

            //Cuenta cuantos elementos tiene el array con los propiedades no nulas
            int contador = 0;

            var propiedadesActualizar = objActualizar.GetType().GetProperties();

            for (int i = 0; i < propiedadesActualizar.Length; i++)
            {
                for ( int j = 0;   j < propiedades.Length;   j++)
                {
                    if (propiedadesActualizar[i].Name.ToString() == propiedades[j].Name.ToString() && propiedades[j].GetValue(obj) != null)
                    {
                        propiedadesActualizar[i].SetValue(objActualizar, propiedades[j].GetValue(obj));
                        contador++;
                        if (contador == propiedadesNoVacias.Length)
                        {
                            return objActualizar;
                        }
                    }
                }
            }
            return null;
        }

        //Comprueba si un objeto tiene todas sus propiedades nulas, si es asi devuelve true, si no devuelve false
        public static bool EsObjetoNulo(object obj)
        {
            var propiedades = obj.GetType().GetProperties();
            var propiedadesNoVacias = propiedades.Where(p => p.GetValue(obj) != null).Select(p => p.Name).ToArray();

            if (propiedadesNoVacias.Length == 0 )
            {
                return true;
            }

            return false;
        }

    }
}
