using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "cvm_idprev", "cvm_riga")]
[Table("TTCVPREVMOV")]
public partial class TTCVPREVMOV
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Commessa
    /// </summary>
    [Key]
    public int cvm_idprev { get; set; }

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cvm_riga { get; set; }

    /// <summary>
    /// ordinamento per la stampa prev/consunt. (a parità di linea/lavorazione, stesso ordinamento)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string cvm_ordin { get; set; } = null!;

    /// <summary>
    /// tipo riga : A=articolo, F=famiglia, L=lavorazione D=descrittivo/titolo paragr. T=totale gruppo (ordinamento)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cvm_tiporiga { get; set; } = null!;

    /// <summary>
    /// cod. articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cvm_codart { get; set; }

    /// <summary>
    /// cod. linea
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? cvm_codcfam { get; set; }

    /// <summary>
    /// Cod. lavorazione
    /// </summary>
    public short cvm_codlavo { get; set; }

    /// <summary>
    /// Descrizione riga preventivo
    /// </summary>
    [Unicode(false)]
    public string? cvm_descr { get; set; }

    /// <summary>
    /// Tipo riga R=solo ricavi, C=solo costi, E=entrambi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cvm_tipoprev { get; set; } = null!;

    /// <summary>
    /// unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? cvm_ump { get; set; }

    /// <summary>
    /// quantità costi (0 per le righe in economia)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cvm_quant { get; set; }

    /// <summary>
    /// prezzo un costi
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cvm_prezzo { get; set; }

    /// <summary>
    /// valore costi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cvm_valore { get; set; }

    /// <summary>
    /// quantità ricavii (0 per le righe in economia)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cvm_quantfa { get; set; }

    /// <summary>
    /// prezzo un. ricavi
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cvm_prezzofa { get; set; }

    /// <summary>
    /// valore  ricavi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cvm_valorefa { get; set; }

    /// <summary>
    /// Note (altre note, interne, non per il cliente)
    /// </summary>
    [Unicode(false)]
    public string? cvm_note { get; set; }

    /// <summary>
    /// Perc ricarico di riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cvm_perrica { get; set; }

    /// <summary>
    /// prezzo listino (un. ricavi)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cvm_prelistfa { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? cvm_descodart { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? cvm_descfam { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? cvm_deslavo { get; set; }
}
