using UnityEngine;
using System.IO.Ports;
using System.Threading;

public class SerialPortConnection
{
    public string portName;
    public int baudRate;
    public SerialPort serialPort;
    public string receivedData;
    private Thread readThread;
    private bool isRunning;

    public void OpenSerialPort()
    {
        try
        {
            serialPort = new SerialPort(portName, baudRate);
            serialPort.ReadTimeout = 10; // Set timeout for reading
            serialPort.Open();
            isRunning = true;

            // Start a background thread to read data
            readThread = new Thread(ReadSerialData);
            readThread.Start();

            Debug.Log("Serial port opened successfully.");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to open serial port: {e.Message}");
        }
    }

    void ReadSerialData()
    {
        while (isRunning && serialPort != null && serialPort.IsOpen)
        {
            try
            {
                string data = serialPort.ReadLine(); // Read data as a line
                lock (this)
                {
                    receivedData = data;
                }
            }
            catch (System.TimeoutException)
            {
                // Ignore timeout exceptions
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error reading from serial port: {e.Message}");
                isRunning = false; // Stop on critical errors
            }
        }
    }

    public void CloseSerialPort()
    {
        isRunning = false;
        if (readThread != null && readThread.IsAlive)
        {
            readThread.Join(); // Wait for the thread to finish
        }

        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Close();
            Debug.Log("Serial port closed.");
        }
    }
}
