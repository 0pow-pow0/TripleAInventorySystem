using UnityEngine;
using System;
using System.Collections.Generic;
/// <summary>
/// Useful to have an order of execution supported by Unity UI
/// </summary>
class ValidatorRulesOrderOfExecution : ScriptableObject
{
    public List<IISValidatorRule> validatorRules;
}