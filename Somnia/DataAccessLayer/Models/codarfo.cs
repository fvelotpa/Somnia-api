using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici attribuiti da Clienti/fornitori (Articoli)
/// </summary>
[PrimaryKey("codditt", "caf_conto", "caf_codart", "caf_codarfo")]
[Table("codarfo")]
[Index("caf_codart", Name = "codarfo_caf_key1")]
[Index("caf_codarfo", Name = "codarfo_caf_key2")]
public partial class codarfo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice cliente/fornitore
    /// </summary>
    [Key]
    public int caf_conto { get; set; }

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string caf_codart { get; set; } = null!;

    /// <summary>
    /// Codice attribuito da cliente o fornitore
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string caf_codarfo { get; set; } = null!;

    /// <summary>
    /// Note, descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? caf_desnote { get; set; }

    /// <summary>
    /// non usato
    /// </summary>
    public short caf_rrfence { get; set; }

    /// <summary>
    /// non usato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal caf_fcorrlt { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? caf_ultagg { get; set; }

    /// <summary>
    /// Nome ultimo utente che ha ins/mod il record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? caf_opnome { get; set; }

    /// <summary>
    /// non usato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal caf_percrip { get; set; }

    /// <summary>
    /// Nome del tag che identifica il cod. articolo nella fattura elettronica
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string? caf_fetag { get; set; }
}
