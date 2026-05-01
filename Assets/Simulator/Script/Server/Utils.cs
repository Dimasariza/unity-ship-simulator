using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static InstrumentsData;

public class Utils : MonoBehaviour
{
    public static bool isValidFix(FixQualityType fixQuality)
    {
        switch(fixQuality)
        {
            case FixQualityType.REAL_TIME_KINEMATIC:
            case FixQualityType.FLOAT_RTK:
                return false;
            default: return true;
        }
    }
}
