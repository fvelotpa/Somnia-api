using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Comanda Retail (testata)
/// </summary>
[PrimaryKey("codditt", "tc_numcom")]
[Table("testcom")]
[Index("codditt", Name = "testcom_KEYCIN")]
[Index("tc_conto", Name = "testcom_Keysec")]
[Index("tc_datcom", Name = "testcom_Keyter")]
public partial class testcom
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Num. comanda
    /// </summary>
    [Key]
    public int tc_numcom { get; set; }

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    public int tc_conto { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short tc_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tc_serie { get; set; } = null!;

    /// <summary>
    /// Data comanda
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tc_datcom { get; set; }

    public int tc_conto2 { get; set; }

    /// <summary>
    /// Riferimento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tc_riferim { get; set; }

    /// <summary>
    /// Cod. Tipo bolla/fattura
    /// </summary>
    public short tc_tipobf { get; set; }

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short tc_codpaga { get; set; }

    /// <summary>
    /// Data inizio pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datapag { get; set; }

    /// <summary>
    /// Codice Agente
    /// </summary>
    public short tc_codagen { get; set; }

    /// <summary>
    /// Codice regime statistico
    /// </summary>
    public short tc_codrsta { get; set; }

    /// <summary>
    /// Codice modalita&apos; trasporto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tc_codport { get; set; }

    /// <summary>
    /// Codice Natura Transazione
    /// </summary>
    public short tc_codntra { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short tc_listino { get; set; }

    /// <summary>
    /// Cod. Controp. vendita/acquisto
    /// </summary>
    public short tc_controp { get; set; }

    /// <summary>
    /// 1.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tc_scont1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tc_scont2 { get; set; }

    /// <summary>
    /// Sconto pagamento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tc_scopag { get; set; }

    /// <summary>
    /// Codice 1.o Magaz.
    /// </summary>
    public short tc_magaz { get; set; }

    /// <summary>
    /// Codice 2.o Magaz.
    /// </summary>
    public short tc_magaz2 { get; set; }

    /// <summary>
    /// Importo Bolli
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_bolli { get; set; }

    /// <summary>
    /// Imposto Spese Incasso
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_speinc { get; set; }

    /// <summary>
    /// Importo Spese Trasporto/Accessorie
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_speacc { get; set; }

    /// <summary>
    /// Scorporo (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_scorpo { get; set; } = null!;

    /// <summary>
    /// Trasporto A cura di
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_acuradi { get; set; } = null!;

    /// <summary>
    /// Codice Vettore
    /// </summary>
    public short tc_vettor { get; set; }

    /// <summary>
    /// Data inizio Trasporto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_dtiniz { get; set; }

    /// <summary>
    /// Ora inizio Trasporto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tc_oriniz { get; set; }

    /// <summary>
    /// Aspetto Est. Beni
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tc_aspetto { get; set; }

    /// <summary>
    /// Totale Colli
    /// </summary>
    public int tc_totcoll { get; set; }

    /// <summary>
    /// Cod. Causale Trasporto
    /// </summary>
    public short tc_caustra { get; set; }

    /// <summary>
    /// Peso lordo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tc_peso { get; set; }

    /// <summary>
    /// Importo imponibile Provvigioni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_impprov { get; set; }

    /// <summary>
    /// Importo Provvigioni 1.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totprov { get; set; }

    /// <summary>
    /// Totale documento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totdoc { get; set; }

    /// <summary>
    /// Importo Incasso(pagamento)/Acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_pagato { get; set; }

    /// <summary>
    /// Importo abbuono
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_abbuono { get; set; }

    /// <summary>
    /// Valore totale omaggi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totomag { get; set; }

    /// <summary>
    /// 1.o codice Iva
    /// </summary>
    public short tc_codiva_1 { get; set; }

    /// <summary>
    /// 2.o codice Iva
    /// </summary>
    public short tc_codiva_2 { get; set; }

    /// <summary>
    /// 3.o codice Iva
    /// </summary>
    public short tc_codiva_3 { get; set; }

    /// <summary>
    /// 4.o codice Iva
    /// </summary>
    public short tc_codiva_4 { get; set; }

    /// <summary>
    /// 5.o codice Iva
    /// </summary>
    public short tc_codiva_5 { get; set; }

    /// <summary>
    /// 6.o codice Iva
    /// </summary>
    public short tc_codiva_6 { get; set; }

    /// <summary>
    /// 7.o codice Iva
    /// </summary>
    public short tc_codiva_7 { get; set; }

    /// <summary>
    /// 8.o codice Iva
    /// </summary>
    public short tc_codiva_8 { get; set; }

    /// <summary>
    /// 1.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imponib_1 { get; set; }

    /// <summary>
    /// 2.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imponib_2 { get; set; }

    /// <summary>
    /// 3.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imponib_3 { get; set; }

    /// <summary>
    /// 4.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imponib_4 { get; set; }

    /// <summary>
    /// 5.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imponib_5 { get; set; }

    /// <summary>
    /// 6.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imponib_6 { get; set; }

    /// <summary>
    /// 7.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imponib_7 { get; set; }

    /// <summary>
    /// 8.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imponib_8 { get; set; }

    /// <summary>
    /// 1.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imposta_1 { get; set; }

    /// <summary>
    /// 2.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imposta_2 { get; set; }

    /// <summary>
    /// 3.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imposta_3 { get; set; }

    /// <summary>
    /// 4.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imposta_4 { get; set; }

    /// <summary>
    /// 5.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imposta_5 { get; set; }

    /// <summary>
    /// 6.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imposta_6 { get; set; }

    /// <summary>
    /// 7.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imposta_7 { get; set; }

    /// <summary>
    /// 8.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_imposta_8 { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short tc_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tc_alfpar { get; set; } = null!;

    /// <summary>
    /// Num. partita
    /// </summary>
    public int tc_numpar { get; set; }

    /// <summary>
    /// Cod. Porto
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tc_porto { get; set; }

    /// <summary>
    /// Cod. esenzione Iva
    /// </summary>
    public short tc_codese { get; set; }

    /// <summary>
    /// Codice Destinazione
    /// </summary>
    public int tc_coddest { get; set; }

    /// <summary>
    /// Addebito Spese Incasso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_flspinc { get; set; } = null!;

    /// <summary>
    /// Addebito Spese Bolli
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_flboll { get; set; } = null!;

    /// <summary>
    /// Doc. Proforma (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_proforma { get; set; } = null!;

    /// <summary>
    /// 2.o Cod. destinazione
    /// </summary>
    public int tc_coddest2 { get; set; }

    /// <summary>
    /// Cod. 2.o Agente
    /// </summary>
    public short tc_codagen2 { get; set; }

    /// <summary>
    /// Importo Provvigioni 2.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totprov2 { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tc_note { get; set; }

    /// <summary>
    /// Cod. Causale Magazzino
    /// </summary>
    public short tc_causale { get; set; }

    /// <summary>
    /// Importo Merce Lordo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totlordo { get; set; }

    /// <summary>
    /// Importo Merce Netto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totmerce { get; set; }

    /// <summary>
    /// Cod. Centro C.A.
    /// </summary>
    public int tc_codcena { get; set; }

    /// <summary>
    /// Cod. aspetto est. beni
    /// </summary>
    public short tc_codaspe { get; set; }

    /// <summary>
    /// Cod. Abi banca cliente
    /// </summary>
    public int tc_abi { get; set; }

    /// <summary>
    /// Cod. Cab banca cliente
    /// </summary>
    public int tc_cab { get; set; }

    /// <summary>
    /// Tot. peso netto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tc_pesonetto { get; set; }

    /// <summary>
    /// Data partita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datpar { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    public int? tc_commeca { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tc_subcommeca { get; set; } = null!;

    /// <summary>
    /// Data scad. 1.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datsca_1 { get; set; }

    /// <summary>
    /// Data scad. 2.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datsca_2 { get; set; }

    /// <summary>
    /// Data scad. 3.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datsca_3 { get; set; }

    /// <summary>
    /// Data scad. 4.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datsca_4 { get; set; }

    /// <summary>
    /// Data scad. 5.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datsca_5 { get; set; }

    /// <summary>
    /// Importo 1. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_impsca_1 { get; set; }

    /// <summary>
    /// Importo 2. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_impsca_2 { get; set; }

    /// <summary>
    /// Importo 3. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_impsca_3 { get; set; }

    /// <summary>
    /// Importo 4. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_impsca_4 { get; set; }

    /// <summary>
    /// Importo 5. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_impsca_5 { get; set; }

    /// <summary>
    /// Vistato S/N T=traf. su palmare ; per Ric. merce : N=caricato in b.o. E=stampate etich. T=preso in car P=sospeso su palm S=complet.riscontro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_vistato { get; set; } = null!;

    /// <summary>
    /// Nome banca 1
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tc_banc1 { get; set; }

    /// <summary>
    /// Nome banca 2
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tc_banc2 { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tc_ultagg { get; set; }

    /// <summary>
    /// Secondo vettore
    /// </summary>
    public short tc_vettor2 { get; set; }

    /// <summary>
    /// Rag.sociale/descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tc_andescr1 { get; set; }

    /// <summary>
    /// Rag.sociale/descrione (2.a parte)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tc_andescr2 { get; set; }

    /// <summary>
    /// Indirizzo
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? tc_anindir { get; set; }

    /// <summary>
    /// Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tc_ancap { get; set; }

    /// <summary>
    /// Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tc_ancitta { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tc_anprov { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? tc_ancodfis { get; set; }

    /// <summary>
    /// Totale acconto già saldato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totacceva { get; set; }

    /// <summary>
    /// Data comp. iva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tc_dtcomiva { get; set; }

    /// <summary>
    /// Spese Imballo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_speimb { get; set; }

    /// <summary>
    /// Tipo pag. rata 1
    /// </summary>
    public short tc_tippaga_1 { get; set; }

    /// <summary>
    /// Tipo pag. rata 2
    /// </summary>
    public short tc_tippaga_2 { get; set; }

    /// <summary>
    /// Tipo pag. rata 3
    /// </summary>
    public short tc_tippaga_3 { get; set; }

    /// <summary>
    /// Tipo pag. rata 4
    /// </summary>
    public short tc_tippaga_4 { get; set; }

    /// <summary>
    /// Tipo pag. rata 5
    /// </summary>
    public short tc_tippaga_5 { get; set; }

    /// <summary>
    /// Cod. ns. banca
    /// </summary>
    public short tc_codbanc { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tc_opnome { get; set; } = null!;

    /// <summary>
    /// Tipo pag. rata 3
    /// </summary>
    public short tc_tippaga_6 { get; set; }

    /// <summary>
    /// Tipo pag. rata 4
    /// </summary>
    public short tc_tippaga_7 { get; set; }

    /// <summary>
    /// Tipo pag. rata 5
    /// </summary>
    public short tc_tippaga_8 { get; set; }

    /// <summary>
    /// Data scad. 3.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datsca_6 { get; set; }

    /// <summary>
    /// Data scad. 4.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datsca_7 { get; set; }

    /// <summary>
    /// Data scad. 5.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datsca_8 { get; set; }

    /// <summary>
    /// Importo 3. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_impsca_6 { get; set; }

    /// <summary>
    /// Importo 4. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_impsca_7 { get; set; }

    /// <summary>
    /// Importo 5. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_impsca_8 { get; set; }

    /// <summary>
    /// anno collezione (anche zero) (TCO)
    /// </summary>
    public short tc_annotco { get; set; }

    /// <summary>
    /// cod. stagione (TCO)
    /// </summary>
    public short tc_codstag { get; set; }

    /// <summary>
    /// cod. linea (solo TCO)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tc_codcfam { get; set; } = null!;

    /// <summary>
    /// Cod. conto fatturazione
    /// </summary>
    public int tc_contfatt { get; set; }

    /// <summary>
    /// cod. divisione CA2
    /// </summary>
    public short tc_coddivi { get; set; }

    /// <summary>
    /// cod cliente CA2
    /// </summary>
    public int tc_codcli { get; set; }

    /// <summary>
    /// Codice Punto Cassa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tc_codrepc { get; set; } = null!;

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short tc_codpaga2 { get; set; }

    /// <summary>
    /// Importo Incasso(pagamento)/Acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_pagato2 { get; set; }

    /// <summary>
    /// Data inizio pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datapag2 { get; set; }

    /// <summary>
    /// Data consegna merce
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datcons { get; set; }

    /// <summary>
    /// Solo a saldo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_soloasa { get; set; } = null!;

    /// <summary>
    /// Data validità promozione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tc_datpromo { get; set; }

    /// <summary>
    /// Ora validità promozione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tc_orpromo { get; set; }

    /// <summary>
    /// Resto in contanti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_resto { get; set; }

    /// <summary>
    /// Codice Tessera \ ID Contratto Condizioni Commerciali 1
    /// </summary>
    public int tc_codtes { get; set; }

    /// <summary>
    /// Pagato2 in valuta  (RETAIL2)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_pagato2v { get; set; }

    /// <summary>
    /// Cambio Pagato2  (RETAIL2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tc_pagato2cambio { get; set; }

    /// <summary>
    /// Codice Valuta Pagato2  (RETAIL2)
    /// </summary>
    public short tc_pagato2valu { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 2
    /// </summary>
    public int tc_codtes2 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 3
    /// </summary>
    public int tc_codtes3 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 4
    /// </summary>
    public int tc_codtes4 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 5
    /// </summary>
    public int tc_codtes5 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 6
    /// </summary>
    public int tc_codtes6 { get; set; }

    /// <summary>
    /// S/N: modulo tessera sanitaria: se N il documento non verrà trasmesso/comunicato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_tsnocomun { get; set; } = null!;

    /// <summary>
    /// Codice lotteria scontrini
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tc_lotteria { get; set; }

    /// <summary>
    /// Cod. 3.o Agente
    /// </summary>
    public short tc_codagen3 { get; set; }

    /// <summary>
    /// Cod. 4.o Agente
    /// </summary>
    public short tc_codagen4 { get; set; }

    /// <summary>
    /// Cod. 5.o Agente
    /// </summary>
    public short tc_codagen5 { get; set; }

    /// <summary>
    /// Cod. 6.o Agente
    /// </summary>
    public short tc_codagen6 { get; set; }

    /// <summary>
    /// Cod. 7.o Agente
    /// </summary>
    public short tc_codagen7 { get; set; }

    /// <summary>
    /// Cod. 8.o Agente
    /// </summary>
    public short tc_codagen8 { get; set; }

    /// <summary>
    /// Cod. 9.o Agente
    /// </summary>
    public short tc_codagen9 { get; set; }

    /// <summary>
    /// Cod. 10.o Agente
    /// </summary>
    public short tc_codagen10 { get; set; }

    /// <summary>
    /// Importo Provvigioni 3.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totprov3 { get; set; }

    /// <summary>
    /// Importo Provvigioni 4.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totprov4 { get; set; }

    /// <summary>
    /// Importo Provvigioni 5.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totprov5 { get; set; }

    /// <summary>
    /// Importo Provvigioni 6.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totprov6 { get; set; }

    /// <summary>
    /// Importo Provvigioni 7.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totprov7 { get; set; }

    /// <summary>
    /// Importo Provvigioni 8.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totprov8 { get; set; }

    /// <summary>
    /// Importo Provvigioni 9.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totprov9 { get; set; }

    /// <summary>
    /// Importo Provvigioni 10.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totprov10 { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotaor)
    /// </summary>
    [Unicode(false)]
    public string? tc_testonota { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotacons)
    /// </summary>
    [Unicode(false)]
    public string? tc_testonotacons { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotafat)
    /// </summary>
    [Unicode(false)]
    public string? tc_testonotafat { get; set; }

    /// <summary>
    /// Sconto pagamento finanziario (nei documenti viene considerato solo nel totale documento come abbuono)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tc_scopagaf { get; set; }

    /// <summary>
    /// Stampa prezzi
    /// </summary>
    public int tc_przstp { get; set; }

    /// <summary>
    /// Tipo stampa prezzi
    /// </summary>
    public int tc_tipoprzstp { get; set; }

    /// <summary>
    /// Modello documento
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tc_modellidoc { get; set; }

    /// <summary>
    /// Totale acconto già saldato codiva 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totacceva2 { get; set; }

    /// <summary>
    /// Saldato fatt. d&apos;acconto codiva 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_salacceva2 { get; set; } = null!;

    /// <summary>
    /// Totale acconto già saldato codiva 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totacceva3 { get; set; }

    /// <summary>
    /// Saldato fatt. d&apos;acconto codiva 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_salacceva3 { get; set; } = null!;

    /// <summary>
    /// Totale acconto già saldato codiva 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tc_totacceva4 { get; set; }

    /// <summary>
    /// Saldato fatt. d&apos;acconto codiva 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_salacceva4 { get; set; } = null!;

    /// <summary>
    /// Codice Iva acconto evaso 1
    /// </summary>
    public short tc_accodiva { get; set; }

    /// <summary>
    /// Codice Iva acconto evaso 2
    /// </summary>
    public short tc_accodiva2 { get; set; }

    /// <summary>
    /// Codice Iva acconto evaso 3
    /// </summary>
    public short tc_accodiva3 { get; set; }

    /// <summary>
    /// Codice Iva acconto evaso 4
    /// </summary>
    public short tc_accodiva4 { get; set; }
}
