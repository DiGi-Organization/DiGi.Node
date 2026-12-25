using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace DiGi.Node
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the text of a <c>map</c> output strictly (25 §5.2): the header is <c>countyId,reference</c> and the declared columns in their order, every line has one finite number in invariant culture for each of them, and no building is named twice.
        /// </summary>
        /// <param name="textReader">The text.</param>
        /// <param name="columns">The columns the manifest declares.</param>
        /// <param name="column">The column whose values the rows hold; null for the first one.</param>
        /// <param name="keys">The buildings of the job's input, outside which no line may name one; null when the file was checked against them before.</param>
        /// <param name="rowCountMax">The largest number of lines after the header.</param>
        /// <param name="message">The rule the text breaks and the line that breaks it, or null.</param>
        /// <returns>The rows, or null when the text breaks a rule.</returns>
        public static List<NodeMapRow>? NodeMapRows(TextReader? textReader, IReadOnlyList<string>? columns, string? column, HashSet<(int CountyId, string Reference)>? keys, int rowCountMax, out string? message)
        {
            message = "The map file cannot be read.";
            if (textReader is null || columns is null || columns.Count == 0)
            {
                return null;
            }

            int index = 0;
            if (column is not null)
            {
                while (index < columns.Count && !string.Equals(columns[index], column, StringComparison.Ordinal))
                {
                    index++;
                }

                if (index == columns.Count)
                {
                    message = $"The map declares no value '{column}'.";
                    return null;
                }
            }

            string header = string.Concat(Constants.MapColumn.CountyId, ",", Constants.MapColumn.Reference, ",", string.Join(",", columns));
            StringBuilder stringBuilder = new();
            List<NodeMapRow> result = [];
            HashSet<(int CountyId, string Reference)> keys_Read = [];
            int number = 0;
            bool isEnd = false;
            while (!isEnd)
            {
                // A line is bounded: a file of one endless line must not fill the memory.
                stringBuilder.Clear();
                int character;
                while ((character = textReader.Read()) >= 0 && character != '\n')
                {
                    if (stringBuilder.Length >= Constants.Limit.MapLineCharacters)
                    {
                        message = $"Line {number + 1} of the map file is too long.";
                        return null;
                    }

                    stringBuilder.Append((char)character);
                }

                isEnd = character < 0;
                if (isEnd && stringBuilder.Length == 0)
                {
                    break;
                }

                if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == '\r')
                {
                    stringBuilder.Length--;
                }

                number++;
                string line = stringBuilder.ToString();
                if (number == 1)
                {
                    if (!string.Equals(line, header, StringComparison.Ordinal))
                    {
                        message = $"The header of the map file must be '{header}'.";
                        return null;
                    }

                    continue;
                }

                if (result.Count >= rowCountMax)
                {
                    message = $"The map file has more than {rowCountMax.ToString(CultureInfo.InvariantCulture)} rows.";
                    return null;
                }

                string[] cells = line.Split(',');
                if (cells.Length != columns.Count + 2)
                {
                    message = $"Line {number} of the map file does not have {columns.Count + 2} cells.";
                    return null;
                }

                string reference = cells[1];
                if (!int.TryParse(cells[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int countyId) || string.IsNullOrWhiteSpace(reference) || reference.IndexOfAny(['"', '\r']) >= 0)
                {
                    message = $"Line {number} of the map file has no valid county part and reference.";
                    return null;
                }

                double value = 0;
                for (int i = 0; i < columns.Count; i++)
                {
                    if (!double.TryParse(cells[i + 2], NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out double value_Temp) || double.IsNaN(value_Temp) || double.IsInfinity(value_Temp))
                    {
                        message = $"Line {number} of the map file has a value that is not a number.";
                        return null;
                    }

                    if (i == index)
                    {
                        value = value_Temp;
                    }
                }

                if (!keys_Read.Add((countyId, reference)))
                {
                    message = $"Line {number} of the map file names a building a second time.";
                    return null;
                }

                if (keys is not null && !keys.Contains((countyId, reference)))
                {
                    message = $"Line {number} of the map file names a building that is not in the job's input.";
                    return null;
                }

                result.Add(new NodeMapRow(countyId, reference, value));
            }

            if (number == 0)
            {
                message = "The map file is empty.";
                return null;
            }

            message = null;
            return result;
        }
    }
}
