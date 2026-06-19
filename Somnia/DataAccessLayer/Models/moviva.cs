using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti Iva (Registri Iva)
/// </summary>
[PrimaryKey("mi_datreg", "mi_numreg", "mi_riga", "codditt", "mi_rigareg")]
[Table("moviva")]
[Index("mi_conto", "mi_datmast", "mi_alfmast", "mi_nummast", "mi_causale", Name = "moviva_i111_1")]
[Index("mi_tregiva", "mi_nregiva", "mi_datreg3", "mi_alfdoc3", "mi_numpro", Name = "moviva_i111_2")]
public partial class moviva
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Data registrazione PN
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime mi_datreg { get; set; }

    /// <summary>
    /// Numero Registrazione
    /// </summary>
    [Key]
    public int mi_numreg { get; set; }

    /// <summary>
    /// Riga registrazione
    /// </summary>
    [Key]
    public int mi_riga { get; set; }

    /// <summary>
    /// Cod. Conto Iva
    /// </summary>
    public int mi_conto { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mi_datmast { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mi_alfmast { get; set; } = null!;

    public int mi_nummast { get; set; }

    /// <summary>
    /// Cod. causale contabile
    /// </summary>
    public short mi_causale { get; set; }

    /// <summary>
    /// Tipo registro Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_tregiva { get; set; } = null!;

    /// <summary>
    /// Num. Registro Iva
    /// </summary>
    public short mi_nregiva { get; set; }

    /// <summary>
    /// data reg. su registro iva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mi_datreg3 { get; set; }

    /// <summary>
    /// Serie documento/Protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mi_alfdoc3 { get; set; } = null!;

    /// <summary>
    /// Numero documento/Protocollo
    /// </summary>
    public int mi_numpro { get; set; }

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mi_datdoc { get; set; }

    /// <summary>
    /// Serie del n. documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mi_alfdoc { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int mi_numdoc { get; set; }

    /// <summary>
    /// Serie Partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mi_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero Partita
    /// </summary>
    public int mi_numpar { get; set; }

    /// <summary>
    /// Esercizio Competenza
    /// </summary>
    public short mi_escomp { get; set; }

    /// <summary>
    /// Cod. Cliente/fornitore/Sottoconto
    /// </summary>
    public int mi_contocf { get; set; }

    /// <summary>
    /// Dare/Avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_darave { get; set; } = null!;

    /// <summary>
    /// Importo Iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mi_importo { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short mi_codiva { get; set; }

    /// <summary>
    /// Aliquota iva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mi_aliqiva { get; set; }

    /// <summary>
    /// Perc. Indeducibilita&apos;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mi_indetr { get; set; }

    /// <summary>
    /// Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mi_imponib { get; set; }

    /// <summary>
    /// Prova/Definitiva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_prodef { get; set; } = null!;

    /// <summary>
    /// Data/Ora elaborazione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? mi_dtorael { get; set; }

    /// <summary>
    /// Codice Contropartita
    /// </summary>
    public int mi_controp { get; set; }

    /// <summary>
    /// Tipo Acquisto
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? mi_tipacq { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short mi_codvalu { get; set; }

    /// <summary>
    /// Importo Iva in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mi_impval { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mi_cambio { get; set; }

    /// <summary>
    /// Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mi_imponibval { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short mi_annpar { get; set; }

    /// <summary>
    /// Reg. di pn integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_integr { get; set; } = null!;

    /// <summary>
    /// Data conpetenza iva (per liquidazione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mi_dtcomiva { get; set; }

    /// <summary>
    /// Data competenza plafond (per stampa plafond)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mi_dtcomplaf { get; set; }

    /// <summary>
    /// Data ult aggiornamento rk (fin qui : 8.0) .............
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mi_ultagg { get; set; }

    /// <summary>
    /// Cod. iva agricola corrispondente
    /// </summary>
    public short mi_codagr { get; set; }

    /// <summary>
    /// Flag per movimento Cee  (M=merci S=servizi) (per intrastat si o no)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_flcee { get; set; } = null!;

    /// <summary>
    /// Flag per movimento RSM  (O=operatore P=privato S=servizi C=cessioni  autofattura servizi )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_flrsm1 { get; set; } = null!;

    /// <summary>
    /// Flag per movimento RSM  (N=con addebito di imposta A= senza addebito di imposta S=servizi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_flrsm2 { get; set; } = null!;

    /// <summary>
    /// Acquisto destinato alla rivendita S/N (per la ventilazione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_rivend { get; set; } = null!;

    /// <summary>
    /// Attività mista  (N=non interessa A= altre attività S=servizi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_mista { get; set; } = null!;

    /// <summary>
    /// Cod. % forfait iva
    /// </summary>
    public short mi_codforf { get; set; }

    /// <summary>
    /// Tipo operazione agricola/coop.agr.
    /// </summary>
    public short mi_topagr { get; set; }

    /// <summary>
    /// alfa (serie) protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mi_alfpro { get; set; } = null!;

    /// <summary>
    /// Iva ad esegibilità differita: numero di riga all&apos;interno della registrazione contabile: per fattura fisso = 0, per incassi = pn_riga
    /// </summary>
    [Key]
    public int mi_rigareg { get; set; }

    /// <summary>
    /// Iva ad esegibilità differita: &apos; &apos;: non interessa, &apos;F&apos;: fattura, &apos;P&apos;: pagamento, &apos;N&apos;: nota di accred a storno fattura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_tipoivaed { get; set; } = null!;

    /// <summary>
    /// Iva ad esegibilità differita: estremi della reg. originaria: per fattura = mi_datreg, per incasso/nota accred = mi_datreg della fattura collegata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mi_ieddatregr { get; set; }

    /// <summary>
    /// Iva ad esegibilità differita: estremi della reg. originaria: per fattura = mi_numreg, per incasso/nota accred = mi_numreg della fattura collegata
    /// </summary>
    public int mi_iednumregr { get; set; }

    /// <summary>
    /// Iva ad esegibilità differita: estremi della reg. originaria: per fattura = mi_rigareg, per incasso/nota accred = mi_rigareg della fattura collegata
    /// </summary>
    public int mi_iedrigaregr { get; set; }

    /// <summary>
    /// Richiesta vidimazione RSM (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_rsmvidim { get; set; } = null!;

    /// <summary>
    /// Data vidimazione RSM
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mi_rsmdtvidim { get; set; }

    /// <summary>
    /// Spesometro: se = S il movimento non verrà estratto dallo spesometro, anche se ce ne sarebbero le caratteristiche
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_nospes { get; set; } = null!;
}
