using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Simula modifiche consolle centri di lavoro (sinottico)
/// </summary>
[Table("sinsimula")]
public partial class sinsimula
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int sm_progr { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short sm_anno { get; set; }

    /// <summary>
    /// Serie numerazione documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sm_serie { get; set; } = null!;

    /// <summary>
    /// Numero ordine
    /// </summary>
    public int sm_numord { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    public int sm_riga { get; set; }

    /// <summary>
    /// Progressivo di ordlist
    /// </summary>
    public int sm_olprogr { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    public short sm_fase { get; set; }

    /// <summary>
    /// Data inizio periodo\Data ordine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sm_datini { get; set; }

    /// <summary>
    /// Data fine periodo\data consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sm_datfin { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sm_quant { get; set; }

    /// <summary>
    /// cod. centro di lavoro
    /// </summary>
    public short sm_centro { get; set; }

    /// <summary>
    /// priorità
    /// </summary>
    public short sm_prior { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string sm_opnome { get; set; } = null!;

    /// <summary>
    /// anno pianificazione (consolle centri di lavoro)
    /// </summary>
    public short sm_annopian { get; set; }

    /// <summary>
    /// Numero pianificazione (consolle centri di lavoro)
    /// </summary>
    public int sm_numpian { get; set; }

    /// <summary>
    /// Flag per indicare se la riga è stata trattata (manualmente) dalla consolle centri di lavoro.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sm_trattatosim { get; set; } = null!;
}
