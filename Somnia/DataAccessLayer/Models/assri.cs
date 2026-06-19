using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Assegnaz. risorse ad arrività da eseg.
/// </summary>
[PrimaryKey("as_tipork", "as_anno", "as_serie", "as_numord", "as_riga", "as_fase", "as_codcent", "codditt")]
public partial class assri
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// tipo rk
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string as_tipork { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short as_anno { get; set; }

    /// <summary>
    /// serie ordine lav.
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string as_serie { get; set; } = null!;

    /// <summary>
    /// n. ordine di lav.
    /// </summary>
    [Key]
    public int as_numord { get; set; }

    /// <summary>
    /// riga ordine di lavoraz.
    /// </summary>
    [Key]
    public int as_riga { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short as_fase { get; set; }

    /// <summary>
    /// cod. centro di lavoro
    /// </summary>
    [Key]
    public short as_codcent { get; set; }

    /// <summary>
    /// % di lavoro assegnato al centro
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal as_percent { get; set; }

    /// <summary>
    /// Valore della lavorazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_valore { get; set; }

    /// <summary>
    /// Valore della manodopera
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_valmo { get; set; }

    /// <summary>
    /// Cod. controp.
    /// </summary>
    public short as_controp { get; set; }

    /// <summary>
    /// Conto Controp.
    /// </summary>
    public int as_contocontr { get; set; }

    /// <summary>
    /// Cod. centro C.A.
    /// </summary>
    public short as_codcena { get; set; }

    /// <summary>
    /// Costo macchina orario
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_cmacora { get; set; }

    /// <summary>
    /// Costo manodopera oarario
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_pagaora { get; set; }

    /// <summary>
    /// costo orario manodopera attrezzaggio (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_pagaoratt { get; set; }

    /// <summary>
    /// costo orario macchina attrezzaggio (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_cmacoratt { get; set; }

    /// <summary>
    /// Unità di lavoro
    /// </summary>
    public short as_unlav { get; set; }

    /// <summary>
    /// Valore della lavorazione in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal as_valorev { get; set; }
}
