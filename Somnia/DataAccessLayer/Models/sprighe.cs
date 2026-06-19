using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "sp_progr", "sp_idelab")]
[Table("sprighe")]
public partial class sprighe
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int sp_progr { get; set; }

    /// <summary>
    /// N° elaborazione (è l&apos;ID della testata) -&gt; sptestate
    /// </summary>
    [Key]
    public int sp_idelab { get; set; }

    /// <summary>
    /// ID del quadro FA SA BL FE FR NE NR DF FN SE TU TA (riepilogo)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? sp_quadro { get; set; }

    /// <summary>
    /// Acquisti = &apos;A&apos;; vendite = &apos;V&apos;; corrispettivi = &apos;C&apos;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_tipmov { get; set; } = null!;

    /// <summary>
    /// Tipo di documento: F = fattura; N = nota di credito; D = nota di debito; C = corrispettivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_tipdoc { get; set; } = null!;

    /// <summary>
    /// Conto c/f se spt_formato = &apos;B&apos; altrimenti an_pariva o an_codfis se spt_formato = &apos;A&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sp_idenCF { get; set; }

    /// <summary>
    /// Cliente o Fornitore (C= cliente, F= fornitore)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_tipoconto { get; set; } = null!;

    /// <summary>
    /// Conto Cliente o Fornitore
    /// </summary>
    public int sp_conto { get; set; }

    /// <summary>
    /// Partita Iva
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? sp_pariva { get; set; }

    /// <summary>
    /// Codice Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? sp_codfis { get; set; }

    /// <summary>
    /// Cognome - dati anagrafici persona fisica non residente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sp_cognome { get; set; }

    /// <summary>
    /// Nome - dati anagrafici persona fisica non residente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sp_nome { get; set; }

    /// <summary>
    /// Ragione sociale - dati anagrafici non residente
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? sp_ragsoc { get; set; }

    /// <summary>
    /// Data di nascita - dati anagrafici persona fisica non residente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sp_datanasc { get; set; }

    /// <summary>
    /// Comune/stato estero - dati anagrafici persona fisica non residente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sp_comuest { get; set; }

    /// <summary>
    /// Provincia - dati anagrafici persona fisica non residente
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? sp_provest { get; set; }

    /// <summary>
    /// Stato estero di nascita - dati anagrafici persona fisica non residente
    /// </summary>
    public int sp_statestnasc { get; set; }

    /// <summary>
    /// Città estera - dati anagrafici persona fisica non residente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sp_cittest { get; set; }

    /// <summary>
    /// Stato estero - dati anagrafici persona fisica non residente
    /// </summary>
    public int sp_statest { get; set; }

    /// <summary>
    /// Indirizzo - dati anagrafici persona fisica non residente
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? sp_indirest { get; set; }

    /// <summary>
    /// Codice identificativo iva (per quadro SE e BL)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sp_idiva { get; set; }

    /// <summary>
    /// Data emissione documento o nota
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sp_datdoc { get; set; }

    /// <summary>
    /// Data registrazione documento o nota
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sp_datreg { get; set; }

    /// <summary>
    /// Serie del documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? sp_alfdoc { get; set; }

    /// <summary>
    /// Numero documento o nota
    /// </summary>
    public int sp_numdoc { get; set; }

    /// <summary>
    /// Noleggio o Leasing (prevedere vari valori a combo , come richoesto dal dettaglio fatture)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_nolleas { get; set; } = null!;

    /// <summary>
    /// Iva non esposta in fattura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_ivanonesp { get; set; } = null!;

    /// <summary>
    /// Reverse charge
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_revcharge { get; set; } = null!;

    /// <summary>
    /// Autofattura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_autfatt { get; set; } = null!;

    /// <summary>
    /// Imponibile o importo complessivo per le operazioni senza fattura o tot imponibile op attive aggr
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_imponibatt { get; set; }

    /// <summary>
    /// Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_impostaatt { get; set; }

    /// <summary>
    /// Totale operazioni con iva non esposta op attive o quadro BL importo cessione di beni op attive
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_ivanonespatt { get; set; }

    /// <summary>
    /// Quadro BL importo prestazioni servizi op attive
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_impserv { get; set; }

    /// <summary>
    /// Totale imponibile note di variazioni op attive
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_imponibvaratt { get; set; }

    /// <summary>
    /// Totale imposta note di variazioni op attive
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_impvaratt { get; set; }

    /// <summary>
    /// Imponibile op passive aggr
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_imponibpass { get; set; }

    /// <summary>
    /// Totale imposta op passive aggr
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_impostapass { get; set; }

    /// <summary>
    /// Totale operazioni con iva non esposta op passive o quadro BL operazioni non soggette BL
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_ivanonesppass { get; set; }

    /// <summary>
    /// Totale imponibile note di variazioni op passive
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_imponibvarpass { get; set; }

    /// <summary>
    /// Totale imposta note di variazioni op passive
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sp_impvarpass { get; set; }

    /// <summary>
    /// A= operazioni black list; B= operazioni con soggetti non residenti; C= acquisti di servizi da non residenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_tipopbl { get; set; } = null!;

    /// <summary>
    /// Data registrazione documento o nota
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sp_datregpn { get; set; }

    /// <summary>
    /// Numero documento o nota
    /// </summary>
    public int sp_numregpn { get; set; }

    /// <summary>
    /// A= operazioni black list; B= operazioni con soggetti non residenti; C= acquisti di servizi da non residenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_picfok { get; set; } = null!;

    /// <summary>
    /// Riga inserita a mano
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_insmanuale { get; set; } = null!;

    /// <summary>
    /// N° di operazioni attive inserite manualmente
    /// </summary>
    public int sp_opattiveman { get; set; }

    /// <summary>
    /// N° di operazioni passive inserite manualmente
    /// </summary>
    public int sp_oppassiveman { get; set; }

    /// <summary>
    /// Documento riepilogativo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_riepilogativo { get; set; } = null!;

    /// <summary>
    /// Fattura figurativa (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sp_ftfg { get; set; } = null!;
}
