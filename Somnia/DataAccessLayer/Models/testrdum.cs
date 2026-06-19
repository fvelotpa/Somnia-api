using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testate Richieste di acquisto
/// </summary>
[PrimaryKey("td_numrda", "td_anno", "td_serie", "td_tipork", "codditt")]
public partial class testrdum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice approvvigionatore
    /// </summary>
    public short td_codappr { get; set; }

    /// <summary>
    /// Tipo rda (O=ord fornit, H=lavoraz)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string td_tipork { get; set; } = null!;

    /// <summary>
    /// Anno ordine
    /// </summary>
    [Key]
    public short td_anno { get; set; }

    /// <summary>
    /// Serie ordine
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string td_serie { get; set; } = null!;

    /// <summary>
    /// Numero rda
    /// </summary>
    [Key]
    public int td_numrda { get; set; }

    /// <summary>
    /// Data emissione rda
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime td_datrda { get; set; }

    /// <summary>
    /// Riferimento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? td_riferim { get; set; }

    /// <summary>
    /// Cod. Tipo bolla/fattura
    /// </summary>
    public short td_tipobf { get; set; }

    /// <summary>
    /// Data consegna merce
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datcons { get; set; }

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short td_codpaga { get; set; }

    /// <summary>
    /// Data inizio pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datapag { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short td_listino { get; set; }

    /// <summary>
    /// Codice 1°  magazzino
    /// </summary>
    public short td_magaz { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short td_valuta { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_cambio { get; set; }

    /// <summary>
    /// Note ordine
    /// </summary>
    [Unicode(false)]
    public string? td_note { get; set; }

    /// <summary>
    /// Rda approvata (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_flappr { get; set; } = null!;

    /// <summary>
    /// Rda inviato/stampato (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_flstam { get; set; } = null!;

    /// <summary>
    /// Cod. esenzione Iva
    /// </summary>
    public short td_codese { get; set; }

    /// <summary>
    /// Commessa CA
    /// </summary>
    public int td_commeca { get; set; }

    /// <summary>
    /// Sottocommessa CA
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string td_subcommeca { get; set; } = null!;

    /// <summary>
    /// Cod. centro di CA
    /// </summary>
    public short td_codcena { get; set; }

    /// <summary>
    /// Magazzino scarico M.P. (mag. impegni)
    /// </summary>
    public short td_magimp { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime td_ultagg { get; set; }

    /// <summary>
    /// Nome operatore ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? td_opnome { get; set; }

    /// <summary>
    /// Nome operatore emittente
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? td_opnomeem { get; set; }

    /// <summary>
    /// Nome operatore approvazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? td_opnomeappr { get; set; }

    /// <summary>
    /// Data approvazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_dtappr { get; set; }

    /// <summary>
    /// Tipo ordine cl. da cui è stato  generato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_ictipork { get; set; } = null!;

    /// <summary>
    /// Anno ord cl. da cui è stato   generato
    /// </summary>
    public short td_icanno { get; set; }

    /// <summary>
    /// Serie ordine cl. da cui è stato  generato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string td_icserie { get; set; } = null!;

    /// <summary>
    /// Numero ordine cl. da cui è stato  generato
    /// </summary>
    public int td_icnum { get; set; }

    /// <summary>
    /// Riga ordine cl. da cui è stato
    /// </summary>
    public int td_icriga { get; set; }
}
