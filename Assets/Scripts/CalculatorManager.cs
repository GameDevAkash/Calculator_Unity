using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CalculatorManager : MonoBehaviour
{
    public TMP_Text expressionText;
    public TMP_Text resultText;

    private string expression = "";

    private bool isResultShown = false;
    private float lastResult = 0f;

    public void OnButtonClick(string value)
    {
        if (isResultShown)
        {
            if (IsOperator(value))
            {
                expression = lastResult.ToString() + value;
            }
            else
            {
                expression = value;
            }

            isResultShown = false;
        }
        else
        {
            expression += value;
        }

        UpdateDisplay();
    }

    public void Clear()
    {
        if (isResultShown)
        {
            ResetAll();
            return;
        }

        if (!string.IsNullOrEmpty(expression))
        {
            expression = expression.Substring(0, expression.Length - 1);
        }

        UpdateDisplay();
    }

    public void ResetAll()
    {
        expression = "";
        lastResult = 0f;
        isResultShown = false;

        UpdateDisplay();
    }

    public void Calculate()
    {
        if (string.IsNullOrEmpty(expression))
            return;

        try
        {
            lastResult = EvaluateExpression(expression);
            isResultShown = true;
        }
        catch
        {
            resultText.text = "Error";
            isResultShown = true;
        }

        UpdateDisplay();
    }

    private float EvaluateExpression(string expr)
    {
        List<float> numbers = new List<float>();
        List<char> operators = new List<char>();

        ParseExpression(expr, numbers, operators);

        for (int i = 0; i < operators.Count; i++)
        {
            if (operators[i] == '*' || operators[i] == '/')
            {
                float result = operators[i] == '*'
                    ? numbers[i] * numbers[i + 1]
                    : numbers[i] / numbers[i + 1];

                numbers[i] = result;
                numbers.RemoveAt(i + 1);
                operators.RemoveAt(i);
                i--;
            }
        }

        float finalResult = numbers[0];

        for (int i = 0; i < operators.Count; i++)
        {
            if (operators[i] == '+')
                finalResult += numbers[i + 1];
            else
                finalResult -= numbers[i + 1];
        }

        return finalResult;
    }

    private void ParseExpression(string expr, List<float> numbers, List<char> operators)
    {
        string currentNumber = "";

        foreach (char c in expr)
        {
            if (char.IsDigit(c) || c == '.')
            {
                currentNumber += c;
            }
            else
            {
                if (!string.IsNullOrEmpty(currentNumber))
                {
                    numbers.Add(float.Parse(currentNumber));
                    currentNumber = "";
                }

                operators.Add(c);
            }
        }

        if (!string.IsNullOrEmpty(currentNumber))
        {
            numbers.Add(float.Parse(currentNumber));
        }
    }
    private void UpdateDisplay()
    {
        if (isResultShown)
        {
            resultText.gameObject.SetActive(true);
            expressionText.gameObject.SetActive(false);

            resultText.text = lastResult.ToString();
        }
        else
        {
            expressionText.gameObject.SetActive(true);
            resultText.gameObject.SetActive(false);

            expressionText.text = expression;
        }
    }

    private bool IsOperator(string value)
    {
        return value == "+" || value == "-" || value == "*" || value == "/";
    }
}