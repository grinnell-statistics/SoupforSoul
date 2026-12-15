using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
[CreateAssetMenu()]
public class RecipeListSO : ScriptableObject
{
    public List<RecipeSO> recipeSOList;
}
