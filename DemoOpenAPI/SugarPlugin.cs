using Microsoft.SemanticKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DemoOpenAPI;

public class SugarPlugin
{
    [KernelFunction, Description("Restuisci la quantità di zuccheri che posso mangiare dato in input il livello di glicemia")]
    public int GetSugarAmount([Description("Livello di glicemia")] int bloodSugarLevel)
    {
        if (bloodSugarLevel < 70)
        {
            return 50; // Consenti 20 grammi di zucchero
        }
        else if (bloodSugarLevel < 180)
        {
            return 35; // Consenti 10 grammi di zucchero
        }
        else
        {
            return 0; // Non consentire zucchero
        }
    }

}
