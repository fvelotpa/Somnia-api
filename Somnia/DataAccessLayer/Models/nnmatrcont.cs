using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// matricole : lettura contatori
/// </summary>
[PrimaryKey("mc_codart", "mc_matric", "mc_dataril", "codditt")]
[Table("nnmatrcont")]
public partial class nnmatrcont
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod articolo del prodotto (modello, articolo)
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mc_codart { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string mc_matric { get; set; } = null!;

    /// <summary>
    /// data rilevazione contatori
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime mc_dataril { get; set; }

    /// <summary>
    /// data fine periodo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mc_datfip { get; set; }

    /// <summary>
    /// cod. cliente (quello che aveva la matricola al momento della rilevazione)
    /// </summary>
    public int mc_conto { get; set; }

    /// <summary>
    /// causale:  I=valore iniziale P=fine periodo C=controllo in intervento F=finale A=azzeramento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_causale { get; set; } = null!;

    /// <summary>
    /// contatore 1 (lettura) (trattare come intero lungo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_cont1 { get; set; }

    /// <summary>
    /// contatore 2 (lettura)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_cont2 { get; set; }

    /// <summary>
    /// contatore3  (lettura)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_cont3 { get; set; }

    /// <summary>
    /// contatore4 (lettura)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_cont4 { get; set; }

    /// <summary>
    /// contatore 1 (scarto tecnico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scat1 { get; set; }

    /// <summary>
    /// contatore 1 (scarto tecnico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scat2 { get; set; }

    /// <summary>
    /// contatore 1 (scarto tecnico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scat3 { get; set; }

    /// <summary>
    /// contatore 1 (scarto tecnico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scat4 { get; set; }

    /// <summary>
    /// oepratore che ha rilevato il contatore (di organig della ditta)
    /// </summary>
    public int mc_opinc { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? mc_note { get; set; }
}
