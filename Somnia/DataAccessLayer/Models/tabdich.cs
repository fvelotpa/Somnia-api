using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici carica dichiarante
/// </summary>
[PrimaryKey("tb_coddich", "tb_anno")]
[Table("tabdich")]
public partial class tabdich
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_coddich { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desdich { get; set; }

    /// <summary>
    /// Codice qualifica per Iva annuale
    /// </summary>
    public short tb_carica { get; set; }

    /// <summary>
    /// Data su Iva annuale da indicare: N=nessuna/C=inizio proced.concors./M=morte contrib.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpdata { get; set; } = null!;
}
