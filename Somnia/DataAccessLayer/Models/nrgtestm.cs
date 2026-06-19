using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Fatture e note di accr. da Energy (testata)
/// </summary>
[Table("nrgtestm")]
public partial class nrgtestm
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo (conatatore)
    /// </summary>
    [Key]
    public int tm_progr { get; set; }

    /// <summary>
    /// data e ora immissione record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_datins { get; set; }

    /// <summary>
    /// trattato S/N/F dal programma di destinazione &lt;-----
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_fltrattato { get; set; } = null!;

    /// <summary>
    /// data e ora trattamento  record &lt;-----
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_ultagg { get; set; }

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    public int tm_conto { get; set; }

    /// <summary>
    /// Tipo documento  A = fatture emesse N=note accredito emesse L=fatt. ricevute J=note accredito ricevute
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short tm_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    public int tm_numdoc { get; set; }

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    /// <summary>
    /// Riferimento (n. doc. utilizzato in Energy)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    /// <summary>
    /// Cod. Tipo fattura
    /// </summary>
    public short tm_tipobf { get; set; }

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
    /// Codice Agente 2
    /// </summary>
    public short tm_codagen2 { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short tm_listino { get; set; }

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
    /// Importo Provvigioni 2.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_totprov2 { get; set; }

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
    /// Numero protocollo
    /// </summary>
    public int tm_numprot { get; set; }

    /// <summary>
    /// Numero registro Iva
    /// </summary>
    public short tm_nregiva { get; set; }

    /// <summary>
    /// Data registrazione da attribuire (fatture passive)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_datregfp { get; set; }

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
    /// Note (piede documento)
    /// </summary>
    [Unicode(false)]
    public string? tm_note { get; set; }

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
    /// Cod. Abi banca cliente
    /// </summary>
    public int tm_abi { get; set; }

    /// <summary>
    /// Cod. Cab banca cliente
    /// </summary>
    public int tm_cab { get; set; }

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
    /// Cod. ns. banca
    /// </summary>
    public short tm_codbanc { get; set; }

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
    /// Cod. Centro C.A.
    /// </summary>
    public int tm_codcena { get; set; }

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
    /// Vistato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_vistato { get; set; } = null!;

    /// <summary>
    /// Data comp. iva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_dtcomiva { get; set; }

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
    /// autorizz. pagamento S/N (solo fatture passive)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_autpag { get; set; } = null!;

    /// <summary>
    /// Cod. conto fatturazione
    /// </summary>
    public int tm_contfatt { get; set; }

    /// <summary>
    /// Codice regime statistico (INTRA)
    /// </summary>
    public short tm_codrsta { get; set; }

    /// <summary>
    /// Codice modalita&apos; trasporto (INTRA)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tm_codport { get; set; }

    /// <summary>
    /// Codice Natura Transazione (INTRA)
    /// </summary>
    public short tm_codntra { get; set; }

    /// <summary>
    /// Codice Agente
    /// </summary>
    public short tm_codagen3 { get; set; }

    /// <summary>
    /// Codice Agente
    /// </summary>
    public short tm_codagen4 { get; set; }

    /// <summary>
    /// Codice Agente
    /// </summary>
    public short tm_codagen5 { get; set; }

    /// <summary>
    /// Sconto pagamento finanziario (nei documenti viene considerato solo nel totale documento come abbuono)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_scopagaf { get; set; }
}
