using System.Collections.Generic;
using UnityEngine;
using System;

public enum ProjectType : byte
{
    Proyecto_2D,
    Proyecto_3D
}

[CreateAssetMenu(fileName = "SO_FormularioProyecto", menuName = "ScriptableObjects/Nuevo Proyecto")]
public class SO_FormularioProyecto : ScriptableObject
{
    public D_SingleProject proyecto;
}

[Serializable]
public struct D_SingleProject
{
    [Header("INSTRUCCIONES")]
    
    [TextArea(4, 6)]
    public string LEEME_PorFavor;
  
    [Space(13)]
    
    [Header("Detalles del Proyecto")]
    
    public string Proyecto;
    
    public ProjectType Tipo;

    [TextArea(3, 7)]
    public string DescripcionBreve;

    [Header("Detalles del Equipo")] [Space(5)]

    public bool DesarrolloEnSolitario;
    
    [Space(13)]
    
    [Tooltip("Agrega a aquellas personas con las que quieras desarrollar tu propio proyecto o las 'CAPACIDADES' que necesitas")]
    public List<string> PosiblesColaboraciones;

    [Tooltip("Escribe aquí cualquier detalle que me falte o que necesites comentar al profesor")]
    [TextArea(3, 7)]
    public string NotasParaVictor;
}