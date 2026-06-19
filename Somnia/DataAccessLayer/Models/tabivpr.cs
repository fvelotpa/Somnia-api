using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testata voci di preventivazione
/// </summary>
[PrimaryKey("codditt", "tb_codivpr")]
[Table("tabivpr")]
public partial class tabivpr
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice voce preventivazione
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codivpr { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_desivpr { get; set; } = null!;

    /// <summary>
    /// Descrizione completa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_desivpr2 { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_note { get; set; }

    /// <summary>
    /// Tipo riga (V=voce prev, A=articolo, B=art libero, C=perc +/- gruppo, E=perc +/- progress, D=descrittivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tiporiga { get; set; } = null!;

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_ump { get; set; }

    /// <summary>
    /// Considera nel totale ricavi (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_constotric { get; set; } = null!;

    /// <summary>
    /// Stampa nell&apos;offerta al cliente (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_stampacli { get; set; } = null!;

    /// <summary>
    /// Classe di ricarico (da 0 a 5)
    /// </summary>
    public short tb_clasric { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codart { get; set; } = null!;

    /// <summary>
    /// Cod. Relazione Listini
    /// </summary>
    public short tb_codpdon { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short tb_codiva { get; set; }
}
