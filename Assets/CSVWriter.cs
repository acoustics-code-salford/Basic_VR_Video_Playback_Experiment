using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CSVWriter : MonoBehaviour
{
    public string fileName;
    public List<string> headers;
    private List<List<string>> privateHeaders;
    // Start is called before the first frame update
    public void Init(string scenario)
    {
        fileName = fileName+"_"+scenario+".csv";
        privateHeaders = new List<List<string>>();
        privateHeaders.Add(headers);
        WriteCSV(privateHeaders, true);
    }

    public void WriteCSV(List<List<string>> data, bool header)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath,"Data", fileName); // Path to the file

        // Create a string builder to store the CSV content
        System.Text.StringBuilder csvContent = new System.Text.StringBuilder();

        // Iterate through each row of data
        for (int i = 0; i < data.Count; i++)
        {
            // Iterate through each column in the row
            for (int j = 0; j < data[i].Count; j++)
            {
                // Append the cell value to the CSV content
                csvContent.Append(data[i][j]);

                // Append a comma between cell values (except for the last cell in the row)
                if (j < data[i].Count - 1)
                {
                    csvContent.Append(",");
                }
            }
            csvContent.Append("\n");
            // Append a new line character after each row (except for the last row)
            if (i < data.Count - 1)
            {
                csvContent.AppendLine();
            }
        }

        // Write the CSV content to the file
        if (header)
        {
            File.WriteAllText(filePath, csvContent.ToString());
        }
        else
        {
            File.AppendAllText(filePath, csvContent.ToString());
        }
        Debug.Log("CSV file written to: " + filePath);
    }

}
