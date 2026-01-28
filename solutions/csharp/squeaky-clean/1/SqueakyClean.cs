using System.Text;
using System.Text.RegularExpressions;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        StringBuilder sb = new StringBuilder();

        // recorremos el identifier
        foreach(char c in identifier){
            
            if(char.IsWhiteSpace(c)){ // si tiene espacios - Task 1
                sb.Append('_');
            }else if(char.IsControl(c)){ // si es control char - Task 2
                sb.Append("CTRL");
            }else if(char.IsLetter(c)){ // si es una letra entonces la agregamos -Task 4
                sb.Append(c);
            }else if(c == '-'){ // IMPORTANTE: mantener los guiones para KebabToCamel
                sb.Append(c);
            }
            
        }
        string cadena = sb.ToString();
        string cadena2 = KebabToCamel(cadena);
        string cadena3 = RemoveGreekLower(cadena2);
        return cadena3;
    }

    // kebab case to camelCase
    public static string KebabToCamel(string palabra)
    {
        if (string.IsNullOrEmpty(palabra)) return palabra;
        
        var words = palabra.Split('-');
        for(int i = 1; i < words.Length; i++){
            if (words[i].Length > 0)
            {
                char firstChar = char.ToUpperInvariant(words[i][0]);
                words[i] = firstChar + words[i].Substring(1); 
            }
        }
        return string.Concat(words);
    }

    public static string RemoveGreekLower(string input)
    {
        return Regex.Replace(input, "[\u03B1-\u03C9]", "");
    }
}