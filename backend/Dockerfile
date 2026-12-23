FROM php:8.3-apache

# Instala e habilita suporte pra usar o SQLite
RUN apt-get update && apt-get install -y libsqlite3-dev \
    && docker-php-ext-install pdo_sqlite \
    && apt-get clean \
    && rm -rf /var/lib/apt/lists

# Habilita módulos úteis do Apache
RUN a2enmod rewrite

# Define a pasta pública
ENV APACHE_DOCUMENT_ROOT=/var/www/html/public

# Atualizando configs do Apache
RUN sed -ri -e 's!/var/www/html!${APACHE_DOCUMENT_ROOT}!g' \
    /etc/apache2/sites-available/*.conf \
    /etc/apache2/apache2.conf \
    /etc/apache2/conf-available/*.conf


WORKDIR /var/www/html