using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "fd_anno", "fd_serie", "fd_numdoc", "fd_riga", "codditt")]
[Table("TTGEGNNPOP")]
public partial class TTGEGNNPOP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Il tipo è sempre &apos;H&apos;
    /// </summary>
    [Key]
    public short fd_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string fd_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int fd_numdoc { get; set; }

    /// <summary>
    /// Riga ordine di prod.
    /// </summary>
    [Key]
    public int fd_riga { get; set; }

    /// <summary>
    /// Codice magazzino
    /// </summary>
    public short fd_magaz { get; set; }

    /// <summary>
    /// Coefficiente di stagionalità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal fd_coefstag { get; set; }

    /// <summary>
    /// Data ordine di produzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime fd_datdoc { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int fd_conto { get; set; }

    /// <summary>
    /// Descrizione conto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? fd_descr { get; set; }

    /// <summary>
    /// Cod. art. (PF)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string fd_codart { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string fd_desart { get; set; } = null!;

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string fd_unmis { get; set; } = null!;

    /// <summary>
    /// Unità di misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string fd_ump { get; set; } = null!;

    /// <summary>
    /// Colli rimanenti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal fd_colres { get; set; }

    /// <summary>
    /// Quantità rimanente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal fd_quares { get; set; }

    /// <summary>
    /// S=selezionato, C=non selezionato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fd_flsel { get; set; } = null!;

    /// <summary>
    /// S=fattibile, C=non fattibili
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fd_moflevas { get; set; } = null!;

    /// <summary>
    /// Codice tipo Bolla/Fattura
    /// </summary>
    public short fd_codtpbf { get; set; }

    /// <summary>
    /// Descrizione TPBF
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? fd_destpbf { get; set; }

    /// <summary>
    /// Data di consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime fd_datcons { get; set; }

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short fd_codpaga { get; set; }
}
