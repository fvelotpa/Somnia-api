using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Note variazioni tecniche alla distinta
/// </summary>
[PrimaryKey("codditt", "dbn_coddb", "dbn_dtinval", "dbn_lottoin", "dbn_commeca", "dbn_codclie", "dbn_codpadre", "dbn_vers", "dbn_codcicl")]
[Table("dbnote")]
public partial class dbnote
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Distinta (cod. padre , se articolo particolare)
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string dbn_coddb { get; set; } = null!;

    /// <summary>
    /// Data inizio revisione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime dbn_dtinval { get; set; }

    /// <summary>
    /// Lotto inizio validità
    /// </summary>
    [Key]
    public int dbn_lottoin { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    [Key]
    public int dbn_commeca { get; set; }

    [Key]
    public int dbn_codclie { get; set; }

    /// <summary>
    /// cod. filtro padre finale
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string dbn_codpadre { get; set; } = null!;

    /// <summary>
    /// Articolo fittizio/fantrasma (S/N)
    /// </summary>
    [Unicode(false)]
    public string? dbn_note { get; set; }

    /// <summary>
    /// Vestione distinta base\ciclo
    /// </summary>
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string dbn_vers { get; set; } = null!;

    /// <summary>
    /// Cod. Ciclo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string dbn_codcicl { get; set; } = null!;

    /// <summary>
    /// path disegno tecnico collegato alla versione
    /// </summary>
    [StringLength(255)]
    public string? dbn_disegno { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? dbn_opnome { get; set; }

    /// <summary>
    /// Data creazione nota
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dbn_dtcreaz { get; set; }

    /// <summary>
    /// Vestione indicata dal cliente
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? dbn_versclie { get; set; }

    /// <summary>
    /// Producibile
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dbn_producibile { get; set; } = null!;
}
