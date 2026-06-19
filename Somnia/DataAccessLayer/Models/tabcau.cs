using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Causali ricorrenti percip.
/// </summary>
[PrimaryKey("tb_codcaus", "tb_anno")]
public partial class tabcau
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codcaus { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione estesa
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_descaus { get; set; }

    /// <summary>
    /// Descrizione ridotta
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_ridotta { get; set; }

    /// <summary>
    /// Codice tributo
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codtri { get; set; }

    /// <summary>
    /// Tipo movimento: 0=generico/1=professionisti/2=provvigioni
    /// </summary>
    public short tb_tpmovim { get; set; }

    /// <summary>
    /// Causale da esporre sul modello
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tb_causa { get; set; } = null!;

    /// <summary>
    /// Cod. tabella contabilizz.  ritenute
    /// </summary>
    public short tb_codtpco { get; set; }

    /// <summary>
    /// Ritenuta a titolo di imposta (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ritimp { get; set; } = null!;
}
