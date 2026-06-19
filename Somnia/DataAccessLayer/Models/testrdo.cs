using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testate Richieste di offerta
/// </summary>
[PrimaryKey("to_rdonum", "to_rdoanno", "to_rdoserie", "to_rdotipork", "codditt")]
[Table("testrdo")]
public partial class testrdo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo rdo (O=ord fornit, H=lavoraz)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string to_rdotipork { get; set; } = null!;

    /// <summary>
    /// Anno ordine
    /// </summary>
    [Key]
    public short to_rdoanno { get; set; }

    /// <summary>
    /// Serie ordine
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string to_rdoserie { get; set; } = null!;

    /// <summary>
    /// Numero rdo
    /// </summary>
    [Key]
    public int to_rdonum { get; set; }

    /// <summary>
    /// Data emissione rdo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime to_datrdo { get; set; }

    /// <summary>
    /// Riferimento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? to_riferim { get; set; }

    /// <summary>
    /// Cod. Tipo bolla/fattura
    /// </summary>
    public short to_tipobf { get; set; }

    /// <summary>
    /// Data consegna merce
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? to_datcons { get; set; }

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short to_codpaga { get; set; }

    /// <summary>
    /// Data inizio pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? to_datapag { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short to_listino { get; set; }

    /// <summary>
    /// Codice 1°  magazzino
    /// </summary>
    public short to_magaz { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short to_valuta { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal to_cambio { get; set; }

    /// <summary>
    /// Note offerta/rdo
    /// </summary>
    [Unicode(false)]
    public string? to_note { get; set; }

    /// <summary>
    /// Rdo approvata (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string to_flappr { get; set; } = null!;

    /// <summary>
    /// Rdo trattata cioè agg. con prezzi/sconti fornitore (S/N)(=offerta ricevuta)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string to_flelab { get; set; } = null!;

    /// <summary>
    /// Cod. esenzione Iva
    /// </summary>
    public short to_codese { get; set; }

    /// <summary>
    /// Commessa CA
    /// </summary>
    public int to_commeca { get; set; }

    /// <summary>
    /// Sottocommessa CA
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string to_subcommeca { get; set; } = null!;

    /// <summary>
    /// Cod. centro di CA
    /// </summary>
    public short to_codcena { get; set; }

    /// <summary>
    /// Magazzino scarico M.P. (impegni collegati)
    /// </summary>
    public short to_magimp { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime to_ultagg { get; set; }

    /// <summary>
    /// Nome operatore ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? to_opnome { get; set; }

    /// <summary>
    /// Nome operatore emittente
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? to_opnomeem { get; set; }

    /// <summary>
    /// Nome operatore approvazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? to_opnomeappr { get; set; }

    /// <summary>
    /// Data approvazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? to_dtappr { get; set; }

    /// <summary>
    /// cod fornitore
    /// </summary>
    public int to_conto { get; set; }
}
