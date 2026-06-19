using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Parcelle/notule (testata)
/// </summary>
[PrimaryKey("tm_numdoc", "tm_anno", "tm_serie", "tm_tipork", "codditt")]
[Table("testpar")]
public partial class testpar
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    public int tm_conto { get; set; }

    /// <summary>
    /// Tipo documento 1=fattura 2=nota accr. storno fatt. 3=avviso di parcella/notula 4=nota accr. 5=corrispettivo
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short tm_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int tm_numdoc { get; set; }

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    /// <summary>
    /// Riferimento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    /// <summary>
    /// Cod. Tipo bolla/fattura
    /// </summary>
    public short tm_tipobf { get; set; }

    /// <summary>
    /// Fatturata (S/N) per le notule
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flfatt { get; set; } = null!;

    /// <summary>
    /// Serie fattura (per le notule)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tm_alffat { get; set; } = null!;

    /// <summary>
    /// Num. fattura (per le notule)
    /// </summary>
    public int tm_numfat { get; set; }

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short tm_codpaga { get; set; }

    /// <summary>
    /// Data inizio pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datapag { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short tm_listino { get; set; }

    /// <summary>
    /// Cod. Controp. vendita/acquisto
    /// </summary>
    public short tm_controp { get; set; }

    /// <summary>
    /// Importo Bolli
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_bolli { get; set; }

    /// <summary>
    /// Imposto Spese Incasso
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_speinc { get; set; }

    /// <summary>
    /// Flag contabilizzato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flcont { get; set; } = null!;

    /// <summary>
    /// Totale documento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totdoc { get; set; }

    /// <summary>
    /// Importo Incasso(pagamento)/Acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_pagato { get; set; }

    /// <summary>
    /// Importo abbuono (non gestito)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_abbuono { get; set; }

    /// <summary>
    /// 1.o codice Iva
    /// </summary>
    public short tm_codiva_1 { get; set; }

    /// <summary>
    /// 2.o codice Iva
    /// </summary>
    public short tm_codiva_2 { get; set; }

    /// <summary>
    /// 3.o codice Iva
    /// </summary>
    public short tm_codiva_3 { get; set; }

    /// <summary>
    /// 4.o codice Iva
    /// </summary>
    public short tm_codiva_4 { get; set; }

    /// <summary>
    /// 5.o codice Iva
    /// </summary>
    public short tm_codiva_5 { get; set; }

    /// <summary>
    /// 6.o codice Iva
    /// </summary>
    public short tm_codiva_6 { get; set; }

    /// <summary>
    /// 7.o codice Iva
    /// </summary>
    public short tm_codiva_7 { get; set; }

    /// <summary>
    /// 8.o codice Iva
    /// </summary>
    public short tm_codiva_8 { get; set; }

    /// <summary>
    /// 1.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponib_1 { get; set; }

    /// <summary>
    /// 2.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponib_2 { get; set; }

    /// <summary>
    /// 3.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponib_3 { get; set; }

    /// <summary>
    /// 4.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponib_4 { get; set; }

    /// <summary>
    /// 5.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponib_5 { get; set; }

    /// <summary>
    /// 6.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponib_6 { get; set; }

    /// <summary>
    /// 7.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponib_7 { get; set; }

    /// <summary>
    /// 8.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponib_8 { get; set; }

    /// <summary>
    /// 1.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imposta_1 { get; set; }

    /// <summary>
    /// 2.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imposta_2 { get; set; }

    /// <summary>
    /// 3.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imposta_3 { get; set; }

    /// <summary>
    /// 4.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imposta_4 { get; set; }

    /// <summary>
    /// 5.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imposta_5 { get; set; }

    /// <summary>
    /// 6.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imposta_6 { get; set; }

    /// <summary>
    /// 7.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imposta_7 { get; set; }

    /// <summary>
    /// 8.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imposta_8 { get; set; }

    /// <summary>
    /// Data fattura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datfat { get; set; }

    /// <summary>
    /// Numero protocollo
    /// </summary>
    public int tm_numprot { get; set; }

    /// <summary>
    /// Numero registro Iva
    /// </summary>
    public short tm_nregiva { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short tm_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tm_alfpar { get; set; } = null!;

    /// <summary>
    /// Num. partita
    /// </summary>
    public int tm_numpar { get; set; }

    /// <summary>
    /// Cod. esenzione Iva
    /// </summary>
    public short tm_codese { get; set; }

    /// <summary>
    /// Addebito Spese Incasso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flspinc { get; set; } = null!;

    /// <summary>
    /// Addebito Spese Bolli
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flbolli { get; set; } = null!;

    /// <summary>
    /// Cod. destinazione
    /// </summary>
    public int tm_coddest { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tm_note { get; set; }

    /// <summary>
    /// Data reg. emissione doc.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datregef { get; set; }

    /// <summary>
    /// Num. reg. emissione doc.
    /// </summary>
    public int tm_numregef { get; set; }

    /// <summary>
    /// Data reg. incasso doc.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datregin { get; set; }

    /// <summary>
    /// Num. reg. incasso doc.
    /// </summary>
    public int tm_numrgin { get; set; }

    /// <summary>
    /// Importo Merce Lordo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totlordo { get; set; }

    /// <summary>
    /// Importo Merce Netto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totmerce { get; set; }

    /// <summary>
    /// Cod. Centro C.A.
    /// </summary>
    public int tm_codcena { get; set; }

    /// <summary>
    /// Cod. Abi banca cliente
    /// </summary>
    public int tm_abi { get; set; }

    /// <summary>
    /// Cod. Cab banca cliente
    /// </summary>
    public int tm_cab { get; set; }

    /// <summary>
    /// Data partita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datpar { get; set; }

    /// <summary>
    /// Anno fattura emessa
    /// </summary>
    public short tm_annfat { get; set; }

    /// <summary>
    /// tipo rk fatt. emessa (per le notule)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_tiporkfat { get; set; } = null!;

    /// <summary>
    /// Commessa
    /// </summary>
    public int? tm_commeca { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tm_subcommeca { get; set; } = null!;

    /// <summary>
    /// Data scad. 1.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_1 { get; set; }

    /// <summary>
    /// Data scad. 2.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_2 { get; set; }

    /// <summary>
    /// Data scad. 3.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_3 { get; set; }

    /// <summary>
    /// Data scad. 4.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_4 { get; set; }

    /// <summary>
    /// Data scad. 5.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_5 { get; set; }

    /// <summary>
    /// Importo 1. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impsca_1 { get; set; }

    /// <summary>
    /// Importo 2. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impsca_2 { get; set; }

    /// <summary>
    /// Importo 3. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impsca_3 { get; set; }

    /// <summary>
    /// Importo 4. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impsca_4 { get; set; }

    /// <summary>
    /// Importo 5. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impsca_5 { get; set; }

    /// <summary>
    /// Incassata S/N (***) (per tabulato notule incassate)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_vistato { get; set; } = null!;

    /// <summary>
    /// Nome banca 1
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tm_banc1 { get; set; }

    /// <summary>
    /// Nome banca 2
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tm_banc2 { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_ultagg { get; set; }

    /// <summary>
    /// Rag.sociale/descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tm_andescr1 { get; set; }

    /// <summary>
    /// Rag.sociale/descrione (2.a parte)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tm_andescr2 { get; set; }

    /// <summary>
    /// Indirizzo
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? tm_anindir { get; set; }

    /// <summary>
    /// Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tm_ancap { get; set; }

    /// <summary>
    /// Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tm_ancitta { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_anprov { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? tm_ancodfis { get; set; }

    /// <summary>
    /// Tipo pag. rata 1
    /// </summary>
    public short tm_tippaga_1 { get; set; }

    /// <summary>
    /// Tipo pag. rata 2
    /// </summary>
    public short tm_tippaga_2 { get; set; }

    /// <summary>
    /// Tipo pag. rata 3
    /// </summary>
    public short tm_tippaga_3 { get; set; }

    /// <summary>
    /// Tipo pag. rata 4
    /// </summary>
    public short tm_tippaga_4 { get; set; }

    /// <summary>
    /// Tipo pag. rata 5
    /// </summary>
    public short tm_tippaga_5 { get; set; }

    /// <summary>
    /// Cod. ns. banca
    /// </summary>
    public short tm_codbanc { get; set; }

    /// <summary>
    /// operatore ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_opnome { get; set; }

    /// <summary>
    /// importo totale ritenuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_ritenut { get; set; }

    /// <summary>
    /// importo enasarco/altra rit. previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_altriprev { get; set; }

    /// <summary>
    /// importo tot. compensi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_compens { get; set; }

    /// <summary>
    /// importo tot. non soggetti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_nonsogg { get; set; }

    /// <summary>
    /// importo tot. cassa commercialisti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_nonsoggiva { get; set; }

    /// <summary>
    /// Cod. causale ricorrente
    /// </summary>
    public short tm_codcaus { get; set; }

    /// <summary>
    /// Cod. tipo assogg. ritenuta acc.
    /// </summary>
    public short tm_codrtac { get; set; }

    /// <summary>
    /// Perc. ritenuta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_perrite { get; set; }

    /// <summary>
    /// Perc.del compenso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_percomp { get; set; }

    /// <summary>
    /// Cod. linea (CA)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tm_codcfam { get; set; } = null!;

    /// <summary>
    /// anno compet. certif.
    /// </summary>
    public short tm_annoc { get; set; }

    /// <summary>
    /// Flag applica cassa cormmercialisti S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flcascom { get; set; } = null!;

    /// <summary>
    /// controlli cambiati
    /// </summary>
    public int tm_ccambiati { get; set; }

    /// <summary>
    /// Cod. id. del compenso
    /// </summary>
    public int tm_rtprogr { get; set; }

    /// <summary>
    /// Perc. cassa comemrcialisti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_cascom { get; set; }

    /// <summary>
    /// data incasso (manuale)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_dtinc { get; set; }

    /// <summary>
    /// Ditta cliente (per contab. com fattura di acq.)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tm_dittcli { get; set; } = null!;

    /// <summary>
    /// E&apos; una fattura di acconto?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_ftacc { get; set; } = null!;

    /// <summary>
    /// Totale acconto già saldato (ftacc=S)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totacceva { get; set; }

    /// <summary>
    /// Saldato fatt. d&apos;acconto  (ftacc=S)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_salacceva { get; set; } = null!;

    /// <summary>
    /// Totale acconto scalati in questo doc.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totaccscal { get; set; }

    /// <summary>
    /// Chi versa ritenuta C=cliente, S=studio (se C=genera f24 per il cliente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_versrt { get; set; } = null!;

    /// <summary>
    /// Flag applica spese gen. S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flspegen { get; set; } = null!;

    /// <summary>
    /// Totale spese generali
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_spegen { get; set; }

    /// <summary>
    /// Perc. spese generali
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_perspegen { get; set; }

    /// <summary>
    /// numero progressivo riga F24 nel caso gen f24 per il cliente
    /// </summary>
    public int tm_mfprogr { get; set; }

    /// <summary>
    /// note compilate in automatico da TABNOTECF per avvisi a cli/for (siamo chiusi per ferie da, ...)
    /// </summary>
    [Unicode(false)]
    public string? tm_notecf { get; set; }

    /// <summary>
    /// Codice Iva Spese Incasso
    /// </summary>
    public short tm_codivaspeinc { get; set; }

    /// <summary>
    /// Codice CUP
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tm_cup { get; set; }

    /// <summary>
    /// Codice CIG
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tm_cig { get; set; }

    /// <summary>
    /// Riferimento ordine Pubblica amministrazione
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tm_riferimpa { get; set; }
}
