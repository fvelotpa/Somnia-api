using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "cs_progr")]
[Table("movclsca")]
[Index("codditt", "cs_intipork", "cs_inanno", "cs_inserie", "cs_innumdoc", "cs_inriga", "cs_outipork", "cs_ouanno", "cs_ouserie", "cs_ounumdoc", "cs_ouriga", Name = "movclsca_key0")]
[Index("codditt", "cs_incodart", "cs_infase", "cs_oucodart", "cs_oufase", Name = "movclsca_key1")]
public partial class movclsca
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int cs_progr { get; set; }

    /// <summary>
    /// Cod. articolo caricato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string cs_incodart { get; set; } = null!;

    /// <summary>
    /// fase (art. gest. a fasi)
    /// </summary>
    public short cs_infase { get; set; }

    /// <summary>
    /// Tipo documento carico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_intipork { get; set; } = null!;

    /// <summary>
    /// Anno documento carico
    /// </summary>
    public short cs_inanno { get; set; }

    /// <summary>
    /// Serie documento carico
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string cs_inserie { get; set; } = null!;

    /// <summary>
    /// Numero documento carico
    /// </summary>
    public int cs_innumdoc { get; set; }

    /// <summary>
    /// Riga documento carico
    /// </summary>
    public int cs_inriga { get; set; }

    /// <summary>
    /// Tipo documento scarico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_outipork { get; set; } = null!;

    /// <summary>
    /// Anno documento scarico
    /// </summary>
    public short cs_ouanno { get; set; }

    /// <summary>
    /// Serie documento scarico
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string cs_ouserie { get; set; } = null!;

    /// <summary>
    /// Numero documento scarico
    /// </summary>
    public int cs_ounumdoc { get; set; }

    /// <summary>
    /// Riga documento scarico
    /// </summary>
    public int cs_ouriga { get; set; }

    /// <summary>
    /// Cod. articolo PF 
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string cs_oucodart { get; set; } = null!;

    /// <summary>
    /// fase (art. gest. a fasi) PF
    /// </summary>
    public short cs_oufase { get; set; }

    /// <summary>
    /// Quant. scaricate MP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_inquant { get; set; }

    /// <summary>
    /// Flag evaso totalmente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_flevas { get; set; } = null!;

    /// <summary>
    /// Quant. scaricate MP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_ouquant { get; set; }

    /// <summary>
    /// Data scarico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cs_datcar { get; set; }

    /// <summary>
    /// Codice magazzino
    /// </summary>
    public short cs_codmaga { get; set; }
}
