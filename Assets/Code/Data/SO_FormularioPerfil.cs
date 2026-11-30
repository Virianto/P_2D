using UnityEngine;
using System;

[Flags]
public enum ProfessionalSkills : byte
{
    Programacion = 1 << 0,
    Modelado_3D = 1 << 1,
    Diseño_2D = 1 << 2,
    Generar_Recursos = 1 << 3,
    Diseño_Escenarios = 1 << 4,
    Trabajo_En_Equipo = 1 << 5,
    Repositorio = 1 << 6,
    Uso_IA = 1 << 7
}

public enum Availability : byte
{
    Ninguna,
    Baja,
    Media,
    Absoluta
}

public enum PreferredTime : byte
{
    PrimerTurno,
    SegundoTurno,
    Ambos
}

[CreateAssetMenu(fileName = "SO_FormularioPerfil", menuName = "ScriptableObjects/Nuevo Perfil")]
public class SO_FormularioPerfil : ScriptableObject
{
    public D_SingleTrainee perfil;
}

[Serializable]
public struct D_SingleTrainee
{
    [Header("INSTRUCCIONES")]
    
    [TextArea(4, 6)]
    public string LEEME_PorFavor;
    
    [Space(13)]
    
    [Header("Datos Personales")]
    
    public string nombre;
    
    [Tooltip("¿Cuál es tu turno preferido?: Primer Turno [9:00 - 11:30] o Segundo Turno [11:30 - 14:00]")]
    public PreferredTime TurnoPreferido;
    
    [Header("Datos Profesionales")]
    
    [Tooltip("Marca tu foco para especializarte y aquello que se te da bien también")]
    public ProfessionalSkills Fortalezas;
    
    [Tooltip("¿Cuánto tiempo puedes dedicar a tu propio proyecto?")]
    public Availability DisponibilidadPersonal;
    
    [Tooltip("¿Cuánto tiempo puedes dedicar a trabajar con más gente de clase si el proyecto es en grupo?")]
    public Availability DisponibilidadEquipo;

    [Tooltip("Escribe aquí cualquier detalle que me falte o que necesites comentar al profesor")]
    [TextArea(3, 7)]
    public string NotasParaVictor;
}

