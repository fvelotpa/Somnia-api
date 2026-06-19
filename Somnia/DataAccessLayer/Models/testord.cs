using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testate Ordini/Impegni/Preventivi
/// </summary>
[PrimaryKey("td_numord", "td_anno", "td_serie", "td_tipork", "codditt")]
[Table("testord")]
[Index("td_codrepc", Name = "testord_td_codrepc")]
[Index("td_datpromo", Name = "testord_td_datpromo")]
[Index("td_retail", Name = "testord_td_retail")]
public partial class testord
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    public int td_conto { get; set; }

    /// <summary>
    /// Tipo ordine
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
    /// Numero ordine
    /// </summary>
    [Key]
    public int td_numord { get; set; }

    /// <summary>
    /// Data ordine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime td_datord { get; set; }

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
    /// Codice Agente
    /// </summary>
    public short td_codagen { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short td_listino { get; set; }

    /// <summary>
    /// Cod. Controp. vendita/acquisto
    /// </summary>
    public short td_controp { get; set; }

    /// <summary>
    /// 1° sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_scont1 { get; set; }

    /// <summary>
    /// 2° sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_scont2 { get; set; }

    /// <summary>
    /// Sconto pagamento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_scopag { get; set; }

    /// <summary>
    /// Codice 1°  magazzino
    /// </summary>
    public short td_magaz { get; set; }

    /// <summary>
    /// Codice 2°  magazzino
    /// </summary>
    public short td_magaz2 { get; set; }

    /// <summary>
    /// Importo Bolli
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_bolli { get; set; }

    /// <summary>
    /// Imposto Spese Incasso
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speinc { get; set; }

    /// <summary>
    /// Importo Spese Trasporto/Accessorie
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speacc { get; set; }

    /// <summary>
    /// Importo Spese Trasporto/Accessorie in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speaccv { get; set; }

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
    /// Scorporo (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_scorpo { get; set; } = null!;

    /// <summary>
    /// Trasporto a cura di
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_acuradi { get; set; } = null!;

    /// <summary>
    /// Codice Vettore
    /// </summary>
    public short td_vettor { get; set; }

    /// <summary>
    /// Totale Colli
    /// </summary>
    public int td_totcoll { get; set; }

    /// <summary>
    /// Causale di trasporto
    /// </summary>
    public short td_caustra { get; set; }

    /// <summary>
    /// Note ordine
    /// </summary>
    [Unicode(false)]
    public string? td_note { get; set; }

    /// <summary>
    /// Ordine evaso (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_flevas { get; set; } = null!;

    /// <summary>
    /// Ordine inviato/stampato (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_flstam { get; set; } = null!;

    /// <summary>
    /// Cod. Porto
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? td_porto { get; set; }

    /// <summary>
    /// Codice 1° destinazione
    /// </summary>
    public int td_coddest { get; set; }

    /// <summary>
    /// Codice 2° destinazione
    /// </summary>
    public int td_coddest2 { get; set; }

    /// <summary>
    /// Cod. esenzione Iva
    /// </summary>
    public short td_codese { get; set; }

    /// <summary>
    /// Cod. 2.o Agente
    /// </summary>
    public short td_codagen2 { get; set; }

    /// <summary>
    /// Peso totale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_peso { get; set; }

    /// <summary>
    /// Peso netto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_pesonetto { get; set; }

    /// <summary>
    /// Codice aspetto esteriore beni
    /// </summary>
    public short td_codaspe { get; set; }

    /// <summary>
    /// Aspetto esteriore dei beni
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? td_aspetto { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short td_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string td_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero partita
    /// </summary>
    public int td_numpar { get; set; }

    /// <summary>
    /// Data partita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datpar { get; set; }

    /// <summary>
    /// Addebita spese incasso (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_flspinc { get; set; } = null!;

    /// <summary>
    /// Addebita spese bolli (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_flboll { get; set; } = null!;

    /// <summary>
    /// Imponibile provvigione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impprov { get; set; }

    /// <summary>
    /// Tot. provvigione 1° agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totprov { get; set; }

    /// <summary>
    /// Tot. provvigione 2° agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totprov2 { get; set; }

    /// <summary>
    /// Acconto all&apos;ordine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_pagato { get; set; }

    /// <summary>
    /// Importo abbuono
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_abbuono { get; set; }

    /// <summary>
    /// Totale omaggi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totomag { get; set; }

    /// <summary>
    /// Totale ordine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totdoc { get; set; }

    /// <summary>
    /// Totale ordine in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totdocv { get; set; }

    /// <summary>
    /// Totale merce netto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? td_totmerce { get; set; }

    /// <summary>
    /// Totale merce netto in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totmercev { get; set; }

    /// <summary>
    /// Totale merce lordo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totlordo { get; set; }

    /// <summary>
    /// Totale merce lordo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totlordov { get; set; }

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
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_codcena { get; set; }

    /// <summary>
    /// Cod. Abi banca cliente
    /// </summary>
    public int td_abi { get; set; }

    /// <summary>
    /// Cod. Cab banca cliente
    /// </summary>
    public int td_cab { get; set; }

    /// <summary>
    /// Bloccato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_blocco { get; set; } = null!;

    /// <summary>
    /// Confermato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_confermato { get; set; } = null!;

    /// <summary>
    /// Rilasciato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_rilasciato { get; set; } = null!;

    /// <summary>
    /// Aperto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_aperto { get; set; } = null!;

    /// <summary>
    /// Magazzino scarico M.P. (mag. impegni)
    /// </summary>
    public short td_magimp { get; set; }

    /// <summary>
    /// Descr. banca
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? td_banc1 { get; set; }

    /// <summary>
    /// Descr. filiale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? td_banc2 { get; set; }

    /// <summary>
    /// Sospeso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_sospeso { get; set; } = null!;

    /// <summary>
    /// Solo a saldo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_soloasa { get; set; } = null!;

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime td_ultagg { get; set; }

    /// <summary>
    /// Secondo vettore
    /// </summary>
    public short td_vettor2 { get; set; }

    /// <summary>
    /// Bolli valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_bolliv { get; set; }

    /// <summary>
    /// Spese acc. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speincv { get; set; }

    /// <summary>
    /// Pagato in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_pagatov { get; set; }

    /// <summary>
    /// Abbuono. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_abbuonov { get; set; }

    /// <summary>
    /// Tot. omaggi in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totomagv { get; set; }

    /// <summary>
    /// Campi cambiati/forzati dall&apos;utente
    /// </summary>
    public int td_ccambiati { get; set; }

    /// <summary>
    /// Spese Imballo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speimb { get; set; }

    /// <summary>
    /// Spese Imballo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_speimbv { get; set; }

    /// <summary>
    /// Cod. ns. banca
    /// </summary>
    public short td_codbanc { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string td_opnome { get; set; } = null!;

    /// <summary>
    /// anno collezione (anche zero) (TCO)
    /// </summary>
    public short td_annotco { get; set; }

    /// <summary>
    /// cod. stagione (TCO)
    /// </summary>
    public short td_codstag { get; set; }

    /// <summary>
    /// cod. linea (solo TCO) &apos; FIN QUI REL 11
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string td_codcfam { get; set; } = null!;

    /// <summary>
    /// Cod. chiamata
    /// </summary>
    public int td_codchia { get; set; }

    /// <summary>
    /// cod (id) attività prevista di commessa
    /// </summary>
    public int td_codattp { get; set; }

    /// <summary>
    /// Cod. conto fatturazione
    /// </summary>
    public int td_contfatt { get; set; }

    /// <summary>
    /// cod. divisione CA2 (non utilzz)
    /// </summary>
    public short td_coddivi { get; set; }

    /// <summary>
    /// cod cliente CA2 (non utilizz)
    /// </summary>
    public int td_codcli { get; set; }

    /// <summary>
    /// Codice Punto Cassa (RETAIL2)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string td_codrepc { get; set; } = null!;

    /// <summary>
    /// Codice stabilimento (Usato solo da RETAIL2 no CADC)
    /// </summary>
    public int td_codstab { get; set; }

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short td_codpaga2 { get; set; }

    /// <summary>
    /// Importo Incasso(pagamento)/Acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_pagato2 { get; set; }

    /// <summary>
    /// Data inizio pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datapag2 { get; set; }

    /// <summary>
    /// Data validità promozione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datpromo { get; set; }

    /// <summary>
    /// Ora validità promozione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_orpromo { get; set; }

    /// <summary>
    /// Resto in contanti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_resto { get; set; }

    /// <summary>
    /// Codice Tessera / ID Contratto Condizioni Commerciali
    /// </summary>
    public int td_codtes { get; set; }

    /// <summary>
    /// Ordine creato col retail (S/N) (RETAIL2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_retail { get; set; } = null!;

    /// <summary>
    /// Pagato2 in valuta  (RETAIL2)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_pagato2v { get; set; }

    /// <summary>
    /// Cambio Pagato2  (RETAIL2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_pagato2cambio { get; set; }

    /// <summary>
    /// Codice Valuta Pagato2  (RETAIL2)
    /// </summary>
    public short td_pagato2valu { get; set; }

    /// <summary>
    /// Data crezione ordine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datcreaz { get; set; }

    /// <summary>
    /// Ora creazione dell&apos;ordine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_orcreaz { get; set; }

    /// <summary>
    /// Operatore che ha creato l&apos;ordine
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? td_opcreaz { get; set; }

    /// <summary>
    /// Anno dich. di intento
    /// </summary>
    public short td_dianno { get; set; }

    /// <summary>
    /// Numero dich. di intento
    /// </summary>
    public int td_dinumero { get; set; }

    /// <summary>
    /// Referente dell&apos;ordine
    /// </summary>
    public int td_organig { get; set; }

    /// <summary>
    /// Codice CUP
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? td_cup { get; set; }

    /// <summary>
    /// Codice CIG
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? td_cig { get; set; }

    /// <summary>
    /// Riferimento ordine Pubblica amministrazione
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? td_riferimpa { get; set; }

    /// <summary>
    /// 1.o codice Iva (il castelletto iva è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    public short td_codiva_1 { get; set; }

    /// <summary>
    /// 2.o codice Iva
    /// </summary>
    public short td_codiva_2 { get; set; }

    /// <summary>
    /// 3.o codice Iva
    /// </summary>
    public short td_codiva_3 { get; set; }

    /// <summary>
    /// 4.o codice Iva
    /// </summary>
    public short td_codiva_4 { get; set; }

    /// <summary>
    /// 5.o codice Iva
    /// </summary>
    public short td_codiva_5 { get; set; }

    /// <summary>
    /// 6.o codice Iva
    /// </summary>
    public short td_codiva_6 { get; set; }

    /// <summary>
    /// 7.o codice Iva
    /// </summary>
    public short td_codiva_7 { get; set; }

    /// <summary>
    /// 8.o codice Iva
    /// </summary>
    public short td_codiva_8 { get; set; }

    /// <summary>
    /// 1.o Imponibile  (il castelletto iva è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_1 { get; set; }

    /// <summary>
    /// 2.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_2 { get; set; }

    /// <summary>
    /// 3.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_3 { get; set; }

    /// <summary>
    /// 4.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_4 { get; set; }

    /// <summary>
    /// 5.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_5 { get; set; }

    /// <summary>
    /// 6.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_6 { get; set; }

    /// <summary>
    /// 7.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_7 { get; set; }

    /// <summary>
    /// 8.o Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponib_8 { get; set; }

    /// <summary>
    /// 1.o Imposta  (il castelletto iva è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_1 { get; set; }

    /// <summary>
    /// 2.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_2 { get; set; }

    /// <summary>
    /// 3.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_3 { get; set; }

    /// <summary>
    /// 4.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_4 { get; set; }

    /// <summary>
    /// 5.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_5 { get; set; }

    /// <summary>
    /// 6.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_6 { get; set; }

    /// <summary>
    /// 7.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_7 { get; set; }

    /// <summary>
    /// 8.o Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imposta_8 { get; set; }

    /// <summary>
    /// 1.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_1 { get; set; }

    /// <summary>
    /// 2.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_2 { get; set; }

    /// <summary>
    /// 3.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_3 { get; set; }

    /// <summary>
    /// 4.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_4 { get; set; }

    /// <summary>
    /// 5.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_5 { get; set; }

    /// <summary>
    /// 6.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_6 { get; set; }

    /// <summary>
    /// 7.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_7 { get; set; }

    /// <summary>
    /// 8.o Imponibile in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_imponibv_8 { get; set; }

    /// <summary>
    /// 1.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_1 { get; set; }

    /// <summary>
    /// 2.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_2 { get; set; }

    /// <summary>
    /// 3.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_3 { get; set; }

    /// <summary>
    /// 4.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_4 { get; set; }

    /// <summary>
    /// 5.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_5 { get; set; }

    /// <summary>
    /// 6.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_6 { get; set; }

    /// <summary>
    /// 7.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_7 { get; set; }

    /// <summary>
    /// 8.o Imposta in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impostav_8 { get; set; }

    /// <summary>
    /// Data scad. 1.a rata  (il castelletto scadenze è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_1 { get; set; }

    /// <summary>
    /// Data scad. 2.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_2 { get; set; }

    /// <summary>
    /// Data scad. 3.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_3 { get; set; }

    /// <summary>
    /// Data scad. 4.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_4 { get; set; }

    /// <summary>
    /// Data scad. 5.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_5 { get; set; }

    /// <summary>
    /// Data scad. 3.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_6 { get; set; }

    /// <summary>
    /// Data scad. 4.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_7 { get; set; }

    /// <summary>
    /// Data scad. 5.a rata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datsca_8 { get; set; }

    /// <summary>
    /// Importo 1. rata (il castelletto scadenze è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_1 { get; set; }

    /// <summary>
    /// Importo 2. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_2 { get; set; }

    /// <summary>
    /// Importo 3. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_3 { get; set; }

    /// <summary>
    /// Importo 4. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_4 { get; set; }

    /// <summary>
    /// Importo 5. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_5 { get; set; }

    /// <summary>
    /// Importo 3. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_6 { get; set; }

    /// <summary>
    /// Importo 4. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_7 { get; set; }

    /// <summary>
    /// Importo 5. rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impsca_8 { get; set; }

    /// <summary>
    /// Tipo pag. rata 1 (il castelletto scadenze è solo informativo per la stampa, non viene ereditato nei doc. di evasione)
    /// </summary>
    public short td_tippaga_1 { get; set; }

    /// <summary>
    /// Tipo pag. rata 2
    /// </summary>
    public short td_tippaga_2 { get; set; }

    /// <summary>
    /// Tipo pag. rata 3
    /// </summary>
    public short td_tippaga_3 { get; set; }

    /// <summary>
    /// Tipo pag. rata 4
    /// </summary>
    public short td_tippaga_4 { get; set; }

    /// <summary>
    /// Tipo pag. rata 5
    /// </summary>
    public short td_tippaga_5 { get; set; }

    /// <summary>
    /// Tipo pag. rata 3
    /// </summary>
    public short td_tippaga_6 { get; set; }

    /// <summary>
    /// Tipo pag. rata 4
    /// </summary>
    public short td_tippaga_7 { get; set; }

    /// <summary>
    /// Tipo pag. rata 5
    /// </summary>
    public short td_tippaga_8 { get; set; }

    /// <summary>
    /// Importo 1. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_1 { get; set; }

    /// <summary>
    /// Importo 2. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_2 { get; set; }

    /// <summary>
    /// Importo 3. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_3 { get; set; }

    /// <summary>
    /// Importo 4. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_4 { get; set; }

    /// <summary>
    /// Importo 5. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_5 { get; set; }

    /// <summary>
    /// Importo 3. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_6 { get; set; }

    /// <summary>
    /// Importo 4. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_7 { get; set; }

    /// <summary>
    /// Importo 5. rata valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_impscav_8 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 2
    /// </summary>
    public int td_codtes2 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 3
    /// </summary>
    public int td_codtes3 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 4
    /// </summary>
    public int td_codtes4 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 5
    /// </summary>
    public int td_codtes5 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 6
    /// </summary>
    public int td_codtes6 { get; set; }

    /// <summary>
    /// Codice status ordine E-COMMERCE
    /// </summary>
    public int td_codsoec { get; set; }

    /// <summary>
    /// ID della transazione di pagamento
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? td_idpagamento { get; set; }

    /// <summary>
    /// ID di tracking della spedizione del corriere
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? td_idtracking { get; set; }

    /// <summary>
    /// ECommerce: numero ordine da app. esterna
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? td_numordweb { get; set; }

    /// <summary>
    /// ECommerce: versione ordine da app. esterna
    /// </summary>
    public int td_versweb { get; set; }

    /// <summary>
    /// note compilate in automatico da TABNOTECF per avvisi a cli/for (siamo chiusi per ferie da, ...)
    /// </summary>
    [Unicode(false)]
    public string? td_notecf { get; set; }

    /// <summary>
    /// Cod. 3.o Agente
    /// </summary>
    public short td_codagen3 { get; set; }

    /// <summary>
    /// Cod. 4.o Agente
    /// </summary>
    public short td_codagen4 { get; set; }

    /// <summary>
    /// Cod. 5.o Agente
    /// </summary>
    public short td_codagen5 { get; set; }

    /// <summary>
    /// Cod. 6.o Agente
    /// </summary>
    public short td_codagen6 { get; set; }

    /// <summary>
    /// Cod. 7.o Agente
    /// </summary>
    public short td_codagen7 { get; set; }

    /// <summary>
    /// Cod. 8.o Agente
    /// </summary>
    public short td_codagen8 { get; set; }

    /// <summary>
    /// Cod. 9.o Agente
    /// </summary>
    public short td_codagen9 { get; set; }

    /// <summary>
    /// Cod. 10.o Agente
    /// </summary>
    public short td_codagen10 { get; set; }

    /// <summary>
    /// Importo Provvigioni 3.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totprov3 { get; set; }

    /// <summary>
    /// Importo Provvigioni 4.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totprov4 { get; set; }

    /// <summary>
    /// Importo Provvigioni 5.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totprov5 { get; set; }

    /// <summary>
    /// Importo Provvigioni 6.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totprov6 { get; set; }

    /// <summary>
    /// Importo Provvigioni 7.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totprov7 { get; set; }

    /// <summary>
    /// Importo Provvigioni 8.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totprov8 { get; set; }

    /// <summary>
    /// Importo Provvigioni 9.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totprov9 { get; set; }

    /// <summary>
    /// Importo Provvigioni 10.o Agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal td_totprov10 { get; set; }

    /// <summary>
    /// Codice Iva Spese Incasso
    /// </summary>
    public short td_codivaspeinc { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotaor)
    /// </summary>
    [Unicode(false)]
    public string? td_testonota { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotacons)
    /// </summary>
    [Unicode(false)]
    public string? td_testonotacons { get; set; }

    /// <summary>
    /// testo della nota (da tabnote letto da anagra.an_codnotafat)
    /// </summary>
    [Unicode(false)]
    public string? td_testonotafat { get; set; }

    /// <summary>
    /// Sconto pagamento finanziario (nei documenti viene considerato solo nel totale documento come abbuono)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_scopagaf { get; set; }

    /// <summary>
    /// Conto destinazione
    /// </summary>
    public int td_contodest { get; set; }

    /// <summary>
    /// Stampa prezzi
    /// </summary>
    public int td_przstp { get; set; }

    /// <summary>
    /// Tipo stampa prezzi
    /// </summary>
    public int td_tipoprzstp { get; set; }

    /// <summary>
    /// Modello documento
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? td_modellidoc { get; set; }

    /// <summary>
    /// Escludi dagli anticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_noant { get; set; } = null!;

    /// <summary>
    /// Escludi dai posticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_nopos { get; set; } = null!;

    /// <summary>
    /// Escludi dagli annullamenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_noann { get; set; } = null!;

    /// <summary>
    /// Codice appalto/contratto, gestito in tabappa
    /// </summary>
    public int td_codappa { get; set; }

    /// <summary>
    /// Impegno/Ordine associato al drop shipping
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_dropship { get; set; } = null!;

    /// <summary>
    /// Percentuale di acconto da versare (per drop shipping)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal td_percacc { get; set; }

    /// <summary>
    /// Acconto versato IVA compresa (per drop shippping)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal td_accvers { get; set; }

    /// <summary>
    /// Data conferma
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? td_datconf { get; set; }

    /// <summary>
    /// Stato dell&apos;ordine (x intercompany)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_iystato { get; set; } = null!;

    /// <summary>
    /// Db. Azienda ordine/impegno di origine
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string td_iycodaz { get; set; } = null!;

    /// <summary>
    /// Db. Esterno ordine/impegno di origine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_iyesterno { get; set; } = null!;

    /// <summary>
    /// Linked server ordine/impegno di origine
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string td_iylinkedserver { get; set; } = null!;

    /// <summary>
    /// Ditta ordine/impegno di origine
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string td_iycodditt { get; set; } = null!;

    /// <summary>
    /// Tipo ordine/impegno origine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string td_iytipo { get; set; } = null!;

    /// <summary>
    /// Anno ordine/impegno di origine
    /// </summary>
    public short td_iyanno { get; set; }

    /// <summary>
    /// Serie ordine/impegno di origine
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string td_iyserie { get; set; } = null!;

    /// <summary>
    /// Numero ordine/impegno di origine
    /// </summary>
    public int td_iynumero { get; set; }

    /// <summary>
    /// Codice Causale Annullamento
    /// </summary>
    public short td_codcaua { get; set; }

    [InverseProperty("testord")]
    public virtual ICollection<movord> movords { get; set; } = new List<movord>();
}
