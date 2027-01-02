
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Recipe", menuName = "Recipe/Create New Recipe")]
public class Recipe : ScriptableObject
{
    public int Id;
    public List<Ingredient> Ingredients;
    public bool Active = false;
    public Item CraftedProduct;

}