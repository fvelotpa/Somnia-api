using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiamate assistenza, matricole (CAS)
/// </summary>
[PrimaryKey("cm_codchia", "cm_matric", "cm_codart", "codditt")]
[Table("nnchimat")]
public partial class nnchimat
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) chiamata (***)
    /// </summary>
    [Key]
    public int cm_codchia { get; set; }

    /// <summary>
    /// matricola
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string cm_matric { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? cm_note { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cm_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string cm_opnome { get; set; } = null!;

    /// <summary>
    /// cod. articolo oggetto della chiamata (modello del prodotto riferito alla matricola sopra indicata) qta = 1
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string cm_codart { get; set; } = null!;
}
