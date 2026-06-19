using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Documenti Car./Scar. Magazzino (testata)
/// </summary>
[PrimaryKey("tm_numdoc", "tm_anno", "tm_serie", "tm_tipork", "codditt")]
[Table("testmag")]
[Index("tm_numfat", "tm_annfat", "tm_alffat", "tm_tiporkfat", "codditt", Name = "testmag_Keyqua")]
[Index("tm_conto", "tm_contfatt", Name = "testmag_Keysec")]
[Index("tm_pronum", "tm_proanno", "tm_proserie", "tm_protipo", "codditt", Name = "testmag_keysix")]
public partial class testmag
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
    /// Tipo documento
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

    public int tm_conto2 { get; set; }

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
    /// Fatturata (S/N) per le bolle
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flfatt { get; set; } = null!;

    /// <summary>
    /// Serie fattura (per le bolle)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tm_alffat { get; set; } = null!;

    /// <summary>
    /// Num. fattura (per le bolle)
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
    /// Codice Agente
    /// </summary>
    public short tm_codagen { get; set; }

    /// <summary>
    /// Codice regime statistico
    /// </summary>
    public short tm_codrsta { get; set; }

    /// <summary>
    /// Codice modalita&apos; trasporto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tm_codport { get; set; }

    /// <summary>
    /// Codice Natura Transazione
    /// </summary>
    public short tm_codntra { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short tm_listino { get; set; }

    /// <summary>
    /// Cod. Controp. vendita/acquisto
    /// </summary>
    public short tm_controp { get; set; }

    /// <summary>
    /// 1.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_scont1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_scont2 { get; set; }

    /// <summary>
    /// Sconto pagamento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_scopag { get; set; }

    /// <summary>
    /// Codice 1.o Magaz.
    /// </summary>
    public short tm_magaz { get; set; }

    /// <summary>
    /// Codice 2.o Magaz.
    /// </summary>
    public short tm_magaz2 { get; set; }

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
    /// Importo Spese Trasporto/Accessorie
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_speacc { get; set; }

    /// <summary>
    /// Importo Spese Trasporto/Accessorie in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_speaccv { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short tm_valuta { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_cambio { get; set; }

    /// <summary>
    /// Scorporo (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_scorpo { get; set; } = null!;

    /// <summary>
    /// Trasporto A cura di
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_acuradi { get; set; } = null!;

    /// <summary>
    /// Codice Vettore
    /// </summary>
    public short tm_vettor { get; set; }

    /// <summary>
    /// Data inizio Trasporto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_dtiniz { get; set; }

    /// <summary>
    /// Ora inizio Trasporto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_oriniz { get; set; }

    /// <summary>
    /// Aspetto Est. Beni
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tm_aspetto { get; set; }

    /// <summary>
    /// Totale Colli
    /// </summary>
    public int tm_totcoll { get; set; }

    /// <summary>
    /// Cod. Causale Trasporto
    /// </summary>
    public short tm_caustra { get; set; }

    /// <summary>
    /// Peso lordo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_peso { get; set; }

    /// <summary>
    /// Flag elaborate provvigioni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flprov { get; set; } = null!;

    /// <summary>
    /// Importo imponibile Provvigioni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impprov { get; set; }

    /// <summary>
    /// Importo Provvigioni 1.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov { get; set; }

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
    /// Importo abbuono
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_abbuono { get; set; }

    /// <summary>
    /// Valore totale omaggi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totomag { get; set; }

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
    /// Fattura da rigenerare, per ddt associato modificato Null=no, S= si
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_1 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_3 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_4 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_5 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_6 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_7 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flagiva_8 { get; set; }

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
    /// Cod. Porto
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tm_porto { get; set; }

    /// <summary>
    /// Cod. esenzione Iva
    /// </summary>
    public short tm_codese { get; set; }

    /// <summary>
    /// Codice Destinazione
    /// </summary>
    public int tm_coddest { get; set; }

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
    /// Doc. Proforma (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_proforma { get; set; } = null!;

    /// <summary>
    /// Sblocca castelletti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tm_flscdb { get; set; }

    /// <summary>
    /// 2.o Cod. destinazione
    /// </summary>
    public int tm_coddest2 { get; set; }

    /// <summary>
    /// Cod. 2.o Agente
    /// </summary>
    public short tm_codagen2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impvuopr { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impvuore { get; set; }

    /// <summary>
    /// generata reg. p.nota stanziamento (solo ddt)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_fleleff { get; set; } = null!;

    /// <summary>
    /// generata reg. p.nota storno stanziamento (solo su DDT)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flelvuo { get; set; } = null!;

    /// <summary>
    /// Importo Provvigioni 2.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov2 { get; set; }

    /// <summary>
    /// 1.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponibv_1 { get; set; }

    /// <summary>
    /// 2.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponibv_2 { get; set; }

    /// <summary>
    /// 3.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponibv_3 { get; set; }

    /// <summary>
    /// 4.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponibv_4 { get; set; }

    /// <summary>
    /// 5.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponibv_5 { get; set; }

    /// <summary>
    /// 6.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponibv_6 { get; set; }

    /// <summary>
    /// 7.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponibv_7 { get; set; }

    /// <summary>
    /// 8.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_imponibv_8 { get; set; }

    /// <summary>
    /// 1.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impostav_1 { get; set; }

    /// <summary>
    /// 2.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impostav_2 { get; set; }

    /// <summary>
    /// 3.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impostav_3 { get; set; }

    /// <summary>
    /// 4.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impostav_4 { get; set; }

    /// <summary>
    /// 5.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impostav_5 { get; set; }

    /// <summary>
    /// 6.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impostav_6 { get; set; }

    /// <summary>
    /// 7.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impostav_7 { get; set; }

    /// <summary>
    /// 8.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impostav_8 { get; set; }

    /// <summary>
    /// Tot. documento in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totdocv { get; set; }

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
    /// Cod. Causale Magazzino
    /// </summary>
    public short tm_causale { get; set; }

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
    /// Importo Merce Lordo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totlordov { get; set; }

    /// <summary>
    /// Importo Merce Netto in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totmercev { get; set; }

    /// <summary>
    /// Cod. Centro C.A.
    /// </summary>
    public int tm_codcena { get; set; }

    /// <summary>
    /// Cod. aspetto est. beni
    /// </summary>
    public short tm_codaspe { get; set; }

    /// <summary>
    /// Cod. Abi banca cliente
    /// </summary>
    public int tm_abi { get; set; }

    /// <summary>
    /// Cod. Cab banca cliente
    /// </summary>
    public int tm_cab { get; set; }

    /// <summary>
    /// Tot. peso netto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_pesonetto { get; set; }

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
    /// tipo rk fatt. emessa (D/K/blank)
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
    /// Vistato S/N T=traf. su palmare ; per Ric. merce : N=caricato in b.o. E=stampate etich. T=preso in car P=sospeso su palm S=complet.riscontro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_vistato { get; set; } = null!;

    /// <summary>
    /// Data reg. storno om.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datregom { get; set; }

    /// <summary>
    /// Num. reg. storno om.
    /// </summary>
    public int tm_numregom { get; set; }

    /// <summary>
    /// Magazzino scarico mat.
    /// </summary>
    public short tm_magimp { get; set; }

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
    /// Nota di prel. evasa (solo note prelievo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flevas { get; set; } = null!;

    /// <summary>
    /// Causale scarico prod.
    /// </summary>
    public short tm_causcap { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_ultagg { get; set; }

    /// <summary>
    /// Secondo vettore
    /// </summary>
    public short tm_vettor2 { get; set; }

    /// <summary>
    /// Bolli valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_bolliv { get; set; }

    /// <summary>
    /// Spese acc. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_speincv { get; set; }

    /// <summary>
    /// Pagato in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_pagatov { get; set; }

    /// <summary>
    /// Abbuono. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_abbuonov { get; set; }

    /// <summary>
    /// Tot. omaggi in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totomagv { get; set; }

    /// <summary>
    /// Importo 1. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impscav_1 { get; set; }

    /// <summary>
    /// Importo 2. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impscav_2 { get; set; }

    /// <summary>
    /// Importo 3. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impscav_3 { get; set; }

    /// <summary>
    /// Importo 4. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impscav_4 { get; set; }

    /// <summary>
    /// Importo 5. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impscav_5 { get; set; }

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
    /// Da Fatturare separatamente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_fattsep { get; set; } = null!;

    /// <summary>
    /// Totale riemesso RF
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totriemrf { get; set; }

    /// <summary>
    /// Totale riemesso RF in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totriemrfv { get; set; }

    /// <summary>
    /// Saldato riemissione RF
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_salriemrf { get; set; } = null!;

    /// <summary>
    /// Totale acconto già saldato codiva 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totacceva { get; set; }

    /// <summary>
    /// Totale acconto già saldato in val. codiva 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totaccevav { get; set; }

    /// <summary>
    /// Saldato fatt. d&apos;acconto codiva 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_salacceva { get; set; } = null!;

    /// <summary>
    /// Data comp. iva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_dtcomiva { get; set; }

    /// <summary>
    /// Campi cambiati/forzati dall&apos;utente
    /// </summary>
    public int tm_ccambiati { get; set; }

    /// <summary>
    /// Spese Imballo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_speimb { get; set; }

    /// <summary>
    /// Spese Imballo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_speimbv { get; set; }

    /// <summary>
    /// Diff. DA per doc. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_diffda { get; set; }

    /// <summary>
    /// Diff. Iva per doc in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_diffiva { get; set; }

    /// <summary>
    /// Costo dogana (extra-doc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_cosdog { get; set; }

    /// <summary>
    /// Costo trasporto (extra-doc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_costrasp { get; set; }

    /// <summary>
    /// Costo vari 1 (extra-doc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_cosvar1 { get; set; }

    /// <summary>
    /// Costo vari 2 (extra-doc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_cosvar2 { get; set; }

    /// <summary>
    /// Costo vari 3 (extra-doc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_cosvar3 { get; set; }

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
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tm_opnome { get; set; } = null!;

    /// <summary>
    /// Tipo pag. rata 3
    /// </summary>
    public short tm_tippaga_6 { get; set; }

    /// <summary>
    /// Tipo pag. rata 4
    /// </summary>
    public short tm_tippaga_7 { get; set; }

    /// <summary>
    /// Tipo pag. rata 5
    /// </summary>
    public short tm_tippaga_8 { get; set; }

    /// <summary>
    /// Importo 3. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impscav_6 { get; set; }

    /// <summary>
    /// Importo 4. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impscav_7 { get; set; }

    /// <summary>
    /// Importo 5. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impscav_8 { get; set; }

    /// <summary>
    /// Data scad. 3.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_6 { get; set; }

    /// <summary>
    /// Data scad. 4.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_7 { get; set; }

    /// <summary>
    /// Data scad. 5.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datsca_8 { get; set; }

    /// <summary>
    /// Importo 3. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impsca_6 { get; set; }

    /// <summary>
    /// Importo 4. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impsca_7 { get; set; }

    /// <summary>
    /// Importo 5. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impsca_8 { get; set; }

    /// <summary>
    /// autorizz. pagamento S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_autpag { get; set; } = null!;

    /// <summary>
    /// anno collezione (anche zero) (TCO)
    /// </summary>
    public short tm_annotco { get; set; }

    /// <summary>
    /// cod. stagione (TCO)
    /// </summary>
    public short tm_codstag { get; set; }

    /// <summary>
    /// cod. linea (solo TCO)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tm_codcfam { get; set; } = null!;

    /// <summary>
    /// id. picking (solo testprb) &apos; sin qui rel 11
    /// </summary>
    public int tm_idpick { get; set; }

    /// <summary>
    /// Cod. chiamata (CAS)
    /// </summary>
    public int tm_codchia { get; set; }

    /// <summary>
    /// Numero contratto (CAS)
    /// </summary>
    public int tm_numcontr { get; set; }

    /// <summary>
    /// Id rinnovo contratto (CAS)
    /// </summary>
    public int tm_rinnid { get; set; }

    /// <summary>
    /// cod (id) attività eseguita di commessa
    /// </summary>
    public int tm_codattc { get; set; }

    /// <summary>
    /// Cod. conto fatturazione
    /// </summary>
    public int tm_contfatt { get; set; }

    /// <summary>
    /// cod. divisione CA2
    /// </summary>
    public short tm_coddivi { get; set; }

    /// <summary>
    /// cod cliente CA2    .... fino qui net 2011
    /// </summary>
    public int tm_codcli { get; set; }

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short tm_codpaga2 { get; set; }

    /// <summary>
    /// Importo Incasso(pagamento)/Acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_pagato2 { get; set; }

    /// <summary>
    /// Data inizio pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datapag2 { get; set; }

    /// <summary>
    /// Resto in contanti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_resto { get; set; }

    /// <summary>
    /// Flag Intrastat (C=cessione, A=acquisto, N=no intra)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_intra { get; set; } = null!;

    /// <summary>
    /// INTRA servizi: di incasso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_codmodi { get; set; } = null!;

    /// <summary>
    /// INTRA servizi: modalità di erogazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_coderog { get; set; } = null!;

    /// <summary>
    /// INTRA servizi: paese di pagamento
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tm_paepag { get; set; } = null!;

    /// <summary>
    /// INTRA: Rettifica documento di periodo precedente (N=no retticica, S=rettifica periodo precedente, X=rettifica di documento non ancora presentato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_intrarettif { get; set; } = null!;

    /// <summary>
    /// INTRA: sezione doganale per rettifiche
    /// </summary>
    public int tm_sezdogrif { get; set; }

    /// <summary>
    /// INTRA: anno per rettifiche
    /// </summary>
    public short tm_annorif { get; set; }

    /// <summary>
    /// INTRA: trimestre rettifiche
    /// </summary>
    public short tm_trimrif { get; set; }

    /// <summary>
    /// INTRA: mese rettifiche
    /// </summary>
    public short tm_meserif { get; set; }

    /// <summary>
    /// INTRA: protocollo rettifiche
    /// </summary>
    public int tm_protrif { get; set; }

    /// <summary>
    /// INTRA: progr sez. 3  rettifiche
    /// </summary>
    public short tm_sez3rif { get; set; }

    /// <summary>
    /// Num. documento x autofattura (per contabilizzaz. documenti ricevuti intrastat)
    /// </summary>
    public int tm_numdoc2 { get; set; }

    /// <summary>
    /// Num. protocollo reg. vendite x  autofattura (per contabilizzaz. documenti ricevuti intrastat)
    /// </summary>
    public int tm_numpro2 { get; set; }

    /// <summary>
    /// Serie protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tm_alfpro { get; set; } = null!;

    /// <summary>
    /// Serie protocollo per autofattura Intra (da implementare)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tm_alfpro2 { get; set; } = null!;

    /// <summary>
    /// Data crezione documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datcreaz { get; set; }

    /// <summary>
    /// Ora creazione del documento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_orcreaz { get; set; }

    /// <summary>
    /// Operatore che ha creato il documento
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_opcreaz { get; set; }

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

    /// <summary>
    /// S/N: modulo tessera sanitaria: se N il documento non verrà trasmesso/comunicato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_tsnocomun { get; set; } = null!;

    /// <summary>
    /// Codice lotteria scontrini
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_lotteria { get; set; }

    /// <summary>
    /// note compilate in automatico da TABNOTECF per avvisi a cli/for (siamo chiusi per ferie da, ...)
    /// </summary>
    [Unicode(false)]
    public string? tm_notecf { get; set; }

    /// <summary>
    /// Cod. 3.o Agente
    /// </summary>
    public short tm_codagen3 { get; set; }

    /// <summary>
    /// Cod. 4.o Agente
    /// </summary>
    public short tm_codagen4 { get; set; }

    /// <summary>
    /// Cod. 5.o Agente
    /// </summary>
    public short tm_codagen5 { get; set; }

    /// <summary>
    /// Cod. 6.o Agente
    /// </summary>
    public short tm_codagen6 { get; set; }

    /// <summary>
    /// Cod. 7.o Agente
    /// </summary>
    public short tm_codagen7 { get; set; }

    /// <summary>
    /// Cod. 8.o Agente
    /// </summary>
    public short tm_codagen8 { get; set; }

    /// <summary>
    /// Cod. 9.o Agente
    /// </summary>
    public short tm_codagen9 { get; set; }

    /// <summary>
    /// Cod. 10.o Agente
    /// </summary>
    public short tm_codagen10 { get; set; }

    /// <summary>
    /// Importo Provvigioni 3.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov3 { get; set; }

    /// <summary>
    /// Importo Provvigioni 4.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov4 { get; set; }

    /// <summary>
    /// Importo Provvigioni 5.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov5 { get; set; }

    /// <summary>
    /// Importo Provvigioni 6.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov6 { get; set; }

    /// <summary>
    /// Importo Provvigioni 7.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov7 { get; set; }

    /// <summary>
    /// Importo Provvigioni 8.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov8 { get; set; }

    /// <summary>
    /// Importo Provvigioni 9.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov9 { get; set; }

    /// <summary>
    /// Importo Provvigioni 10.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov10 { get; set; }

    /// <summary>
    /// Codice Iva Spese Incasso
    /// </summary>
    public short tm_codivaspeinc { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotacons)
    /// </summary>
    [Unicode(false)]
    public string? tm_testonotacons { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotafat)
    /// </summary>
    [Unicode(false)]
    public string? tm_testonotafat { get; set; }

    /// <summary>
    /// Sconto pagamento finanziario (nei documenti viene considerato solo nel totale documento come abbuono)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_scopagaf { get; set; }

    /// <summary>
    /// Conto destinazione
    /// </summary>
    public int tm_contodest { get; set; }

    /// <summary>
    /// Stampa prezzi
    /// </summary>
    public int tm_przstp { get; set; }

    /// <summary>
    /// Tipo stampa prezzi
    /// </summary>
    public int tm_tipoprzstp { get; set; }

    /// <summary>
    /// Stato invio a magazzino automatico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_mgastato { get; set; } = null!;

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
    /// anno compet. certif.
    /// </summary>
    public short tm_annoc { get; set; }

    /// <summary>
    /// Perc. enasarco
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_perenas { get; set; }

    /// <summary>
    /// Tipo documento di origine se duplicato da altro documento &apos;Proforma&apos;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tm_protipo { get; set; }

    /// <summary>
    /// Serie documento di origine se duplicato da altro documento &apos;Proforma&apos;
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tm_proserie { get; set; }

    /// <summary>
    /// Anno documento di origine se duplicato da altro documento &apos;Proforma&apos;
    /// </summary>
    public short tm_proanno { get; set; }

    /// <summary>
    /// Numero documento di origine se duplicato da altro documento &apos;Proforma&apos;
    /// </summary>
    public int tm_pronum { get; set; }

    /// <summary>
    /// Fattura proforma evasa da altro documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_proevasa { get; set; } = null!;

    /// <summary>
    /// Modello documento
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tm_modellidoc { get; set; }

    /// <summary>
    /// Importo enasarco forzato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_enasman { get; set; } = null!;

    /// <summary>
    /// Totale acconto già saldato codiva 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totacceva2 { get; set; }

    /// <summary>
    /// Totale acconto già saldato in val. codiva 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totaccevav2 { get; set; }

    /// <summary>
    /// Saldato fatt. d&apos;acconto codiva 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_salacceva2 { get; set; } = null!;

    /// <summary>
    /// Totale acconto già saldato codiva 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totacceva3 { get; set; }

    /// <summary>
    /// Totale acconto già saldato in val. codiva 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totaccevav3 { get; set; }

    /// <summary>
    /// Saldato fatt. d&apos;acconto codiva 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_salacceva3 { get; set; } = null!;

    /// <summary>
    /// Totale acconto già saldato codiva 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totacceva4 { get; set; }

    /// <summary>
    /// Totale acconto già saldato in val. codiva 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totaccevav4 { get; set; }

    /// <summary>
    /// Saldato fatt. d&apos;acconto codiva 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_salacceva4 { get; set; } = null!;

    /// <summary>
    /// Codice Iva acconto evaso 1
    /// </summary>
    public short tm_accodiva { get; set; }

    /// <summary>
    /// Codice Iva acconto evaso 2
    /// </summary>
    public short tm_accodiva2 { get; set; }

    /// <summary>
    /// Codice Iva acconto evaso 3
    /// </summary>
    public short tm_accodiva3 { get; set; }

    /// <summary>
    /// Codice Iva acconto evaso 4
    /// </summary>
    public short tm_accodiva4 { get; set; }

    /// <summary>
    /// Codice appalto/contratto, gestito in tabappa
    /// </summary>
    public int tm_codappa { get; set; }

    /// <summary>
    /// Aliquota estera (OSS)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_aliqest { get; set; }

    /// <summary>
    /// Stato del documento (x intercompany)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_iystato { get; set; } = null!;

    /// <summary>
    /// Db. Azienda documento di origine
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string tm_iycodaz { get; set; } = null!;

    /// <summary>
    /// Db. Esterno documento di origine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_iyesterno { get; set; } = null!;

    /// <summary>
    /// Linked server documento di origine
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tm_iylinkedserver { get; set; } = null!;

    /// <summary>
    /// Ditta documento di origine
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tm_iycodditt { get; set; } = null!;

    /// <summary>
    /// Tipo documento di origine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_iytipo { get; set; } = null!;

    /// <summary>
    /// Anno documento di origine
    /// </summary>
    public short tm_iyanno { get; set; }

    /// <summary>
    /// Serie documento di origine
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tm_iyserie { get; set; } = null!;

    /// <summary>
    /// Numero documento di origine
    /// </summary>
    public int tm_iynumero { get; set; }

    [InverseProperty("testmag")]
    public virtual ICollection<movmag> movmags { get; set; } = new List<movmag>();
}
