using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Reparti
/// </summary>
[PrimaryKey("tb_codrere", "codditt")]
[Table("tabrere")]
public partial class tabrere
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice reparto
    /// </summary>
    [Key]
    public int tb_codrere { get; set; }

    /// <summary>
    /// Descrizione reparto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desrere { get; set; }

    /// <summary>
    /// Listino generico associato
    /// </summary>
    public short tb_listino { get; set; }

    /// <summary>
    /// Prevalenza listino : R=reparto C=cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flprelis { get; set; } = null!;

    /// <summary>
    /// Codice stabilimento
    /// </summary>
    public int tb_codstab { get; set; }

    /// <summary>
    /// Codice Magazzino per i resi
    /// </summary>
    public short tb_codmagr { get; set; }

    /// <summary>
    /// Codice Magazzino per i difettosi
    /// </summary>
    public short tb_codmagd { get; set; }

    /// <summary>
    /// Classe di sconto associata
    /// </summary>
    public short tb_clascon { get; set; }

    /// <summary>
    /// Prevalenza classe di sconto : R=reparto C=cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flpresco { get; set; } = null!;
}
