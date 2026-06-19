using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Cast. Contropartite Note di prelievo
/// </summary>
[PrimaryKey("tm_numdoc", "tm_anno", "tm_serie", "tm_tipork", "codditt")]
[Table("testprbc")]
[Index("tm_codrepc", Name = "testprbc_tm_codrepc")]
[Index("tm_datpromo", Name = "testprbc_tm_datpromo")]
[Index("tm_datsco", Name = "testprbc_tm_datsco")]
[Index("tm_progchiu", Name = "testprbc_tm_progchiu")]
[Index("tm_retail", Name = "testprbc_tm_retail")]
public partial class testprbc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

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
    /// 1.o cod. contropartita
    /// </summary>
    public short tm_ccontr_1 { get; set; }

    /// <summary>
    /// 2.o cod. contropartita
    /// </summary>
    public short tm_ccontr_2 { get; set; }

    /// <summary>
    /// 3.o cod. contropartita
    /// </summary>
    public short tm_ccontr_3 { get; set; }

    /// <summary>
    /// 4.o cod. contropartita
    /// </summary>
    public short tm_ccontr_4 { get; set; }

    /// <summary>
    /// 5.o cod. contropartita
    /// </summary>
    public short tm_ccontr_5 { get; set; }

    /// <summary>
    /// 6.o cod. contropartita
    /// </summary>
    public short tm_ccontr_6 { get; set; }

    /// <summary>
    /// 7.o cod. contropartita
    /// </summary>
    public short tm_ccontr_7 { get; set; }

    /// <summary>
    /// 8.o cod. contropartita
    /// </summary>
    public short tm_ccontr_8 { get; set; }

    /// <summary>
    /// 9.o cod. contropartita
    /// </summary>
    public short tm_ccontr_9 { get; set; }

    /// <summary>
    /// 10.o cod. contropartita
    /// </summary>
    public short tm_ccontr_10 { get; set; }

    /// <summary>
    /// 11.o cod. contropartita
    /// </summary>
    public short tm_ccontr_11 { get; set; }

    /// <summary>
    /// 12.o cod. contropartita
    /// </summary>
    public short tm_ccontr_12 { get; set; }

    /// <summary>
    /// 13.o cod. contropartita
    /// </summary>
    public short tm_ccontr_13 { get; set; }

    /// <summary>
    /// 14.o cod. contropartita
    /// </summary>
    public short tm_ccontr_14 { get; set; }

    /// <summary>
    /// 15.o cod. contropartita
    /// </summary>
    public short tm_ccontr_15 { get; set; }

    /// <summary>
    /// 16.o cod. contropartita
    /// </summary>
    public short tm_ccontr_16 { get; set; }

    /// <summary>
    /// 17.o cod. contropartita
    /// </summary>
    public short tm_ccontr_17 { get; set; }

    /// <summary>
    /// 18.o cod. contropartita
    /// </summary>
    public short tm_ccontr_18 { get; set; }

    /// <summary>
    /// 19.o cod. contropartita
    /// </summary>
    public short tm_ccontr_19 { get; set; }

    /// <summary>
    /// 20.o cod. contropartita
    /// </summary>
    public short tm_ccontr_20 { get; set; }

    /// <summary>
    /// 1.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_1 { get; set; }

    /// <summary>
    /// 2.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_2 { get; set; }

    /// <summary>
    /// 3.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_3 { get; set; }

    /// <summary>
    /// 1.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_4 { get; set; }

    /// <summary>
    /// 5.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_5 { get; set; }

    /// <summary>
    /// 6.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_6 { get; set; }

    /// <summary>
    /// 7.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_7 { get; set; }

    /// <summary>
    /// 8.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_8 { get; set; }

    /// <summary>
    /// 9.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_9 { get; set; }

    /// <summary>
    /// 10.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_10 { get; set; }

    /// <summary>
    /// 11.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_11 { get; set; }

    /// <summary>
    /// 12.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_12 { get; set; }

    /// <summary>
    /// 13.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_13 { get; set; }

    /// <summary>
    /// 14.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_14 { get; set; }

    /// <summary>
    /// 15.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_15 { get; set; }

    /// <summary>
    /// 16.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_16 { get; set; }

    /// <summary>
    /// 17.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_17 { get; set; }

    /// <summary>
    /// 18.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_18 { get; set; }

    /// <summary>
    /// 19.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_19 { get; set; }

    /// <summary>
    /// 20.o Importo controp.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcont_20 { get; set; }

    /// <summary>
    /// 1.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_1 { get; set; }

    /// <summary>
    /// 2.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_2 { get; set; }

    /// <summary>
    /// 3.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_3 { get; set; }

    /// <summary>
    /// 4.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_4 { get; set; }

    /// <summary>
    /// 5.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_5 { get; set; }

    /// <summary>
    /// 6.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_6 { get; set; }

    /// <summary>
    /// 7.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_7 { get; set; }

    /// <summary>
    /// 8.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_8 { get; set; }

    /// <summary>
    /// 9.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_9 { get; set; }

    /// <summary>
    /// 10.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_10 { get; set; }

    /// <summary>
    /// 11.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_11 { get; set; }

    /// <summary>
    /// 12.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_12 { get; set; }

    /// <summary>
    /// 13.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_13 { get; set; }

    /// <summary>
    /// 14.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_14 { get; set; }

    /// <summary>
    /// 15.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_15 { get; set; }

    /// <summary>
    /// 16.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_16 { get; set; }

    /// <summary>
    /// 17.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_17 { get; set; }

    /// <summary>
    /// 18.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_18 { get; set; }

    /// <summary>
    /// 19.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_19 { get; set; }

    /// <summary>
    /// 20.o Importo controp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_impcontv_20 { get; set; }

    /// <summary>
    /// Data stampa scontrino  (RETAIL2)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_datsco { get; set; }

    /// <summary>
    /// Ora stampa scontrino (RETAIL2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_orasco { get; set; }

    /// <summary>
    /// Numero scontrino (RETAIL2)
    /// </summary>
    public int tm_numsco { get; set; }

    /// <summary>
    /// Identificativo chiusura cassa (RETAIL2)
    /// </summary>
    public int tm_progchiu { get; set; }

    /// <summary>
    /// Documento creato col retail (S/N) (RETAIL2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_retail { get; set; } = null!;

    /// <summary>
    /// Codice Punto Cassa (RETAIL2)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tm_codrepc { get; set; } = null!;

    /// <summary>
    /// Codice stabilimento (Usato solo da RETAIL2 no CADC)
    /// </summary>
    public int tm_codstab { get; set; }

    /// <summary>
    /// Data validità promozione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datpromo { get; set; }

    /// <summary>
    /// Ora validità promozione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_orpromo { get; set; }

    /// <summary>
    /// Codice Tessera / ID Contratto Condizioni Commerciali 1
    /// </summary>
    public int tm_codtes { get; set; }

    /// <summary>
    /// Pagato2 in valuta  (RETAIL2)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_pagato2v { get; set; }

    /// <summary>
    /// Cambio Pagato2  (RETAIL2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tm_pagato2cambio { get; set; }

    /// <summary>
    /// Codice Valuta Pagato2  (RETAIL2)
    /// </summary>
    public short tm_pagato2valu { get; set; }

    /// <summary>
    /// Documento di taxfree (S/N) (RETAIL2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_taxfree { get; set; } = null!;

    /// <summary>
    /// Lo scontrino è stato stampato (S/N) (RETAIL2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_scostp { get; set; } = null!;

    /// <summary>
    /// Anno dich. di intento
    /// </summary>
    public short tm_dianno { get; set; }

    /// <summary>
    /// Numero dich. di intento
    /// </summary>
    public int tm_dinumero { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 2
    /// </summary>
    public int tm_codtes2 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 3
    /// </summary>
    public int tm_codtes3 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 4
    /// </summary>
    public int tm_codtes4 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 5
    /// </summary>
    public int tm_codtes5 { get; set; }

    /// <summary>
    /// ID Contratto Condizioni Commerciali 6
    /// </summary>
    public int tm_codtes6 { get; set; }

    /// <summary>
    /// Data comp. plafond (dich. int.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_didataplaf { get; set; }

    /// <summary>
    /// Numero documento ricevuto completo (vedi telecom/enel/...) usato dalla fatturazione ellettronica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_numdocex { get; set; }

    /// <summary>
    /// tipo soggetto (C=cli., F=forn.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_ditipo { get; set; } = null!;

    /// <summary>
    /// Codice registratore di Cassa
    /// </summary>
    public int tm_codreec { get; set; }

    /// <summary>
    /// Numero azzeramento registratore di cassa
    /// </summary>
    public int tm_azzsco { get; set; }

    /// <summary>
    /// Matricola Registratore di Cassa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tm_regcasmatr { get; set; }

    /// <summary>
    /// tipo soggetto (C=cli., F=forn.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_di2tipo { get; set; } = null!;

    /// <summary>
    /// Anno seconda dich. di intento
    /// </summary>
    public short tm_di2anno { get; set; }

    /// <summary>
    /// Numero seconda dich. di intento
    /// </summary>
    public int tm_di2numero { get; set; }

    /// <summary>
    /// Importo seconda dich. di intento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_di2importo { get; set; }

    /// <summary>
    /// Importo dich. di intento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tm_diimporto { get; set; }
}
