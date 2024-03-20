using System;
using System.Linq;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace DataClasses {
  class DataTools {
  public void Shuffle<T>(T[] array)
    {
        // Create a random number generator
        System.Random rng = new System.Random();

        // Perform the Fisher-Yates shuffle algorithm
        int n = array.Length;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = array[k];
            array[k] = array[n];
            array[n] = value;
        }
  }
  }
  public enum WaypointStage {
      start,
      approach, 
      rescind,
      finish,
      numStages
    }
  public class WaypointData
  {
    public WaypointStage stage = WaypointStage.start;
    public string aisle;
    public Vector3 start;
    public Vector3 approach;
    public Vector3 rescind;
    public Vector3 finish;
  }
  public class CSVWriter
{
    private string filePath; // Name of the CSV file
    public CSVWriter(string fileName) {
      filePath = fileName;
    }
    public void WriteCSV(List<List<string>> data)
    {
        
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

            // Append a new line character after each row (except for the last row)
            if (i < data.Count - 1)
            {
                csvContent.AppendLine();
            }
        }

        // Write the CSV content to the file
        File.WriteAllText(filePath, csvContent.ToString());

        Debug.Log("CSV file written to: " + filePath);
    }
}
}
