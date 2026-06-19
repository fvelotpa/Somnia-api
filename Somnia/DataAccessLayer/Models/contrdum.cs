using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Controlli da effettuare (Q)
/// </summary>
[PrimaryKey("cd_conto", "cd_codcent", "cd_codart", "cd_codsgme", "cd_codcaum", "cd_fase", "cd_rigac", "cd_dtinval", "codditt")]
public partial class contrdum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. fornitore
    /// </summary>
    [Key]
    public int cd_conto { get; set; }

    /// <summary>
    /// cod. centro di lavoro (solo per lav. interne, per ora)
    /// </summary>
    [Key]
    public short cd_codcent { get; set; }

    /// <summary>
    /// cod. articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string cd_codart { get; set; } = null!;

    /// <summary>
    /// cod. sottogruppo merc. (alternativo a codart)
    /// </summary>
    [Key]
    public short cd_codsgme { get; set; }

    /// <summary>
    /// cod. causale di magazzino
    /// </summary>
    [Key]
    public short cd_codcaum { get; set; }

    /// <summary>
    /// id. fase (solo per lav. interne per ora)
    /// </summary>
    [Key]
    public short cd_fase { get; set; }

    /// <summary>
    /// progressivo riga (sequenza, modificabile da utente)
    /// </summary>
    [Key]
    public int cd_rigac { get; set; }

    /// <summary>
    /// Tipo controllo da effettuare
    /// </summary>
    public short cd_codtcon { get; set; }

    /// <summary>
    /// Cod. piano di campionamento
    /// </summary>
    public short cd_codpcam { get; set; }

    /// <summary>
    /// cod. classe
    /// </summary>
    public short cd_codclaq { get; set; }

    /// <summary>
    /// cod. livello
    /// </summary>
    public short cd_codlivq { get; set; }

    /// <summary>
    /// datain. validità (?)
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime cd_dtinval { get; set; }

    /// <summary>
    /// data fine validità (?)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cd_dtfival { get; set; }
}
