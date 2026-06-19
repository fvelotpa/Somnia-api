using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "pi_annopian", "pi_numpian", "pi_centro")]
[Table("sinpianif")]
public partial class sinpianif
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno pianificazione (consolle centri di lavoro)
    /// </summary>
    [Key]
    public short pi_annopian { get; set; }

    /// <summary>
    /// Numero pianificazione (consolle centri di lavoro)
    /// </summary>
    [Key]
    public int pi_numpian { get; set; }

    /// <summary>
    /// Centro di lavoro
    /// </summary>
    [Key]
    public int pi_centro { get; set; }

    /// <summary>
    /// Data creazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pi_datacreaz { get; set; }

    /// <summary>
    /// Data stampa
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pi_datastampa { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string pi_descrizione { get; set; } = null!;

    /// <summary>
    /// Nome operatore creazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string pi_opnome { get; set; } = null!;
}
